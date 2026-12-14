using UnityEngine;

public class Breakable : MonoBehaviour
{
    // Fields
    [Header("Refs")]
    [SerializeField] private Explodable explodable;
    [SerializeField] private ExplosionForce explosionForce;

    [Header("Stats")]
    [SerializeField] private int hp;
    [SerializeField] private int value;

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
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<MainChar>(out MainChar mainChar))
        {
            HP -= mainChar.damage;
        }
    }

    // my functions
    private void Break()
    {
        GameoverManager.score += value;
        OnBreak(this);
        explodable.explode();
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
