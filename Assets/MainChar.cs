using UnityEngine;

public class MainChar : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.AddForce(Vector2.left * 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
