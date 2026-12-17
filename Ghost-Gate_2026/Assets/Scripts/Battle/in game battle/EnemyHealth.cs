using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 30;

    [SerializeField]
    private int currentHealth;

    [Header("Death Event")]
    public UnityEvent onDeath;

    [Header("Hit Effect")]
    public HitEffect hitEffect;

    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (hitEffect == null)
            hitEffect = GetComponent<HitEffect>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        Debug.Log(gameObject.name + " HP: " + currentHealth);

        // ★ 추가: 공통 피격음 재생
        if (damage > 0)
        {
            HitSound.Play();
        }

        // 피격 이펙트 실행
        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        onDeath?.Invoke();

        gameObject.SetActive(false);
    }
}