using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Random = System.Random;

public class TruchanButton : MonoBehaviour
{
  [SerializeField] public KeyCode keyboardButton;
  [HideInInspector] public float duration;
  float durationTimer;
  [HideInInspector] public int damage;
  public Animator anim;
  public ParticleSystem pressParticle;
  public UnityEvent<TruchanButton> OnButtonDestroyed;
  [SerializeField] public AudioClip buttonDestroyedSound;
  public SpriteRenderer spriteRenderer;
  bool damageDealt = false;
    bool isPressed = false;
    [SerializeField] TextMeshProUGUI letter;

  private void Awake()
  {
    durationTimer = duration;
    if (anim == null)
      anim = GetComponent<Animator>();
    if (spriteRenderer == null)
      spriteRenderer = GetComponent<SpriteRenderer>();
  }

  protected virtual void Update()
  {
    durationTimer += Time.deltaTime;
    spriteRenderer.color = Color.Lerp(Color.white, Color.darkRed, Mathf.InverseLerp(0, duration, durationTimer));
    //if (durationTimer > duration && damageDealt == false && isPressed == false)
    //{
    //  //Utilities.DealDamageToPlayer(damage, true);
    //  damageDealt = true;
    //  Destroy(gameObject);
    //  OnButtonDestroyed?.Invoke(this);
    //}
  }

    public void RandomLetter(KeyCode code)
    {
        keyboardButton = code;
        letter.text = keyboardButton.ToString().ToUpper();
    }
  public virtual void OnPressed()
  {
        isPressed = true;
        anim.SetTrigger("pressDissapear");
        pressParticle.transform.SetParent(null);
        pressParticle.Play();
        Destroy(pressParticle, 2.5f);
        Destroy(gameObject, .5f);
        OnButtonDestroyed.Invoke(this);
  }

  private void OnDestroy()
  {
  }
}
