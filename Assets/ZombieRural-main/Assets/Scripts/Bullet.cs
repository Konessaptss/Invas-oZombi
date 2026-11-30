using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 1;
    public float lifetime = 2f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            // Unity 6: linearVelocity (substitui o antigo velocity)
            rb.linearVelocity = transform.right * speed;
        }

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Ignora o Player e outras balas
        if (col.CompareTag("Player") || col.CompareTag("Bullet")) return;

        // Causa dano ao inimigo, se ele tiver o componente ZombieHealth
        ZombieHealth z = col.GetComponent<ZombieHealth>();
        if (z != null) z.TakeDamage(damage);

        // Destrói a bala ao acertar algo sólido (não-trigger)
        if (!col.isTrigger) Destroy(gameObject);
    }
}