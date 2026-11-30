using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int contactDamage = 10;
    public float damageCooldown = 0.8f;
    public Slider healthBar;

    public SpriteRenderer spriteRenderer; 
    Color corOriginal;
    public Color corDano = Color.red;
    public float duracaoPiscar = 0.15f;
    
    int currentHealth;
    float nextDamageTime;
    public bool dead; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();

         if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            corOriginal = spriteRenderer.color;

    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateBar();
        if (currentHealth == 0) Die();
    }

    public void Heal(int amount)
    {
        if (dead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateBar();
    }

    void OnTriggerStay2D(Collider2D col)
    {
        if (col.CompareTag("Zombie") && Time.time >= nextDamageTime)
        {
            nextDamageTime = Time.time + damageCooldown;
            TakeDamage(contactDamage);
        }
    }

    void UpdateBar()
    {
        if (healthBar != null)
            healthBar.value = (float)currentHealth / maxHealth;
    }

    void Die()
    {
        dead = true;
        if (GameManager.Instance != null)
            GameManager.Instance.Defeat();
        else
            Debug.LogWarning("GameManager não encontrado!");
    }

    IEnumerator PiscarDano()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = corDano;
        yield return new WaitForSecondsRealtime(duracaoPiscar);
        spriteRenderer.color = corOriginal;
    }


}