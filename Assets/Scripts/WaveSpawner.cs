using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] List<BoxCollider2D> buttonSpawnZones;
    [SerializeField] List<TruchanButton> randomButtonPool;
    [SerializeField] public UnityEvent OnWaveFinished;
    [SerializeField] public UnityEvent OnWaveCollectionFinished;
    List<TruchanButton> currentWaveButtons = new();
    [SerializeField] AudioManager audioManager;
    [SerializeField] bool allKeys = true;
    [SerializeField] TruchanButton normalRandomButton;
    [SerializeField] TruchanButton holdRandomButton;
    [SerializeField] TruchanButton quickRandomButton;
    [SerializeField] bool randomButtons = true;
    [SerializeField] int damageToNotPressAllButtons = 12;
    bool finishedWaveCollection;
    bool isTutorial = true;
    [SerializeField] AudioManager audioService;
    [SerializeField] AudioClip wrongButtonPressedClip;
    List<KeyCode> listLetter = new List<KeyCode>()
    {
        KeyCode.Q,KeyCode.W,KeyCode.E,KeyCode.R,KeyCode.T,KeyCode.Y,KeyCode.U,KeyCode.I ,KeyCode.O,KeyCode.P,
    KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.F,KeyCode.G,KeyCode.H,KeyCode.J,KeyCode.K,KeyCode.L,
    KeyCode.Z,KeyCode.X,KeyCode.C,KeyCode.V,KeyCode.B,KeyCode.N,KeyCode.M
    };
    private void Awake()
    {
    }

    public IEnumerator SpawnWaveCollection(ButtonWaveCollection waveCollection)
    {
        for (int i = 0; i < waveCollection.waves.Count; i++)
        {
            var wave = waveCollection.waves[i];
            SpawnButtonWave(wave);

            // Espera hasta que se presionen todos los botones O se agote el tiempo (lo que pase primero)
            float elapsed = 0f;
            while (elapsed < wave.timeToPressAllButtons && currentWaveButtons.Any())
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Si acá todavía quedan botones, es porque se acabó el tiempo (no porque los presionó todos)
            if (currentWaveButtons.Any())
            {
                Utilities.DealDamageToPlayer(damageToNotPressAllButtons);
                audioService.PlaySFX(wrongButtonPressedClip);

                foreach (var btn in currentWaveButtons)
                {
                    if (btn != null)
                        Destroy(btn.gameObject);
                }

                i--; // repite la misma wave
            }

            if (i != waveCollection.waves.Count - 1)
            {
                OnWaveFinished?.Invoke();
                yield return new WaitForSeconds(wave.timeUntilNextWave);
            }
        }

        OnWaveCollectionFinished?.Invoke();
    }
    private void Update()
    {
    }

    private void SpawnButtonWave(ButtonWave buttonWave)
    {
        if (randomButtons)
        {
            currentWaveButtons = new();
            int allButtonsPossibles =
                buttonWave.normalRandomButtons +
                buttonWave.holdRandomButtons +
                buttonWave.quickRandomButtons;
            System.Random rnd = new System.Random();
            List<KeyCode> randomKeys = new List<KeyCode>();
            randomKeys = listLetter
                .OrderBy(b => rnd.Next())
                .Take(allButtonsPossibles)
                .ToList();

            for (int i = 0; i < buttonWave.normalRandomButtons; i++)
            {
                var button = SpawnButton(buttonWave, normalRandomButton);
                button.RandomLetter(randomKeys.First());
                randomKeys.RemoveAt(0);
            }
            for (int i = 0; i < buttonWave.holdRandomButtons; i++)
            {
                var button = SpawnButton(buttonWave, holdRandomButton);
                button.RandomLetter(randomKeys.First());
                randomKeys.RemoveAt(0);
            }
            for (int i = 0; i < buttonWave.quickRandomButtons; i++)
            {
                var button = SpawnButton(buttonWave, quickRandomButton);
                button.RandomLetter(randomKeys.First());
                randomKeys.RemoveAt(0);
            }
        }
        else
        {
            currentWaveButtons = new();
            if (buttonWave.spawnRandomButtons)
            {
                List<int> spawnedButtons = new();
                for (int i = 0; i < buttonWave.randomButtonAmount; i++)
                {
                    int? randomButtonIndex = null;
                    while (randomButtonIndex.HasValue == false || spawnedButtons.Contains(randomButtonIndex.Value))
                    {
                        randomButtonIndex = Random.Range(0, randomButtonPool.Count);
                    }
                    spawnedButtons.Add(randomButtonIndex.Value);
                    if (spawnedButtons.Count == randomButtonPool.Count)
                        spawnedButtons.Clear();
                    SpawnButton(buttonWave, randomButtonPool[randomButtonIndex.Value]);
                }
            }
            else
            {
                foreach (var buttonPrefab in buttonWave.specificButtons)
                {
                    SpawnButton(buttonWave, buttonPrefab);
                }
            }
        }
    }

    private TruchanButton SpawnButton(ButtonWave wave, TruchanButton buttonPrefab)
    {
        var spawnedButton = Instantiate(buttonPrefab);
        spawnedButton.duration = isTutorial? 999999999:  wave.timeToPressAllButtons;
        spawnedButton.damage = isTutorial? 0:  wave.buttonDamage;
        int iterations = 0;
        while (iterations < 15 && IsButtonOverlappingOtherButtons(spawnedButton))
        {
            spawnedButton.transform.position = GetRandomPositionInBounds(buttonSpawnZones[Random.Range(0, buttonSpawnZones.Count)].bounds);
            iterations++;
        }
        if (iterations == 15)
            Debug.LogWarning("Iterations exceeded when spawning button");
        currentWaveButtons.Add(spawnedButton);
        spawnedButton.OnButtonDestroyed.AddListener(OnButtonDestroyed);
        return spawnedButton;
    }

    private void OnButtonDestroyed(TruchanButton obj)
    {
        currentWaveButtons.Remove(obj);
        audioManager.PlaySFX(obj.buttonDestroyedSound);
    }

    private bool IsButtonOverlappingOtherButtons(TruchanButton button)
    {
        var sprite = button.GetComponent<SpriteRenderer>();
        var buttonsInScene = Object.FindObjectsByType<TruchanButton>(FindObjectsSortMode.InstanceID).Where(x => !x.Equals(button));
        foreach (var buttonInScene in buttonsInScene)
        {
            var buttonInSceneSprite = buttonInScene.GetComponent<SpriteRenderer>();
            if (sprite.bounds.Intersects(buttonInSceneSprite.bounds))
            {
                return true;
            }
        }
        return false;
    }


    private Vector3 GetRandomPositionInBounds(Bounds bounds)
    {
        return new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );
    }

    private void OnButtonDestroyed()
    {

    }

    internal void IsntTutorial() => isTutorial = false;
}
