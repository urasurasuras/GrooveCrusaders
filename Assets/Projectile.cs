using UnityEngine;

public class Projectile : MonoBehaviour
{
    public GameObject owner;
    public float speed;
    public float lifetime = 5f;

    Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);

        if (speed == 0) return;
        rb.linearVelocity = transform.right * speed;
    }

    // 2D physics: the projectile has a trigger Collider2D on the prefab.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (owner && other.gameObject == owner) return;

        if (other.CompareTag("Player"))
        {
            print("HIT");
        }
    }
}
