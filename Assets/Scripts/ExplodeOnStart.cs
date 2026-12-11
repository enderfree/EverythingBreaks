using UnityEngine;

public class ExplodeOnStart : MonoBehaviour
{
    [SerializeField] private Explodable explodable;
    [SerializeField] private ExplosionForce explosionForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        explodable.explode();
        explosionForce.doExplosion(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
