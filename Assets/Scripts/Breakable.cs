using System.Collections.Generic;
using UnityEngine;

public class Breakable : ExplodableAddon
{
    // Fields
    [Header("Refs")]
    [SerializeField] private ExplosionForce explosionForce;
    [SerializeField] private Rigidbody2D rb;

    [Header("Stats")]
    [SerializeField] private int hp;
    [SerializeField] private int value;

    private AudioSource speaker;
    private AudioClip hitAudio;
    private AudioClip breakAudio;

    public delegate void Broke(Breakable whatBroke);
    public static event Broke OnBreak;

    // Monobehavior
    private void Start()
    {
        if (explosionForce == null)
        {
            explosionForce = GameObject.FindAnyObjectByType<ExplosionForce>();
        }

        if (explodable == null)
        {
            explodable = GetComponent<Explodable>();
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<MainChar>(out MainChar mainChar))
        {
            speaker = mainChar.speaker;
            hitAudio = mainChar.hitAudio;
            breakAudio = mainChar.breakAudio;
            HP -= mainChar.damage;
        }
    }

    // ExplodableAddon
    public override void OnFragmentsGenerated(List<GameObject> fragments)
    {
        foreach (GameObject fragment in fragments)
        {
            Rigidbody2D frb = fragment.GetComponent<Rigidbody2D>();
            frb.gravityScale = 0f;
            frb.sharedMaterial = rb.sharedMaterial;
        }
    }

    // my functions
    private void Break()
    {
        GameoverManager.score += value;
        OnBreak(this);
        explodable.explode();
        speaker.PlayOneShot(breakAudio);
        explosionForce.doExplosion(transform.position);
    }

    // Getters and Setters
    private int HP
    {
        get
        {
            return hp;
        }
        set
        {
            hp = value;
            speaker.PlayOneShot(hitAudio, 4f);

            if (hp <= 0)
            {
                Break();
            }
        }
    }

    public int Value
    {
        get
        {
            return value;
        }
    }
}
