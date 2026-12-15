using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Input")]
    public Key attackKey = Key.E;

    [Header("Attack Settings")]
    public int attackDamage = 10;
    public float attackRange = 0.5f;
    public float attackOffset = 0.6f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    [Header("Animation")]
    public Animator animator;

    private float nextAttackTime;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[attackKey].wasPressedThisFrame
            && Time.time >= nextAttackTime)
        {
            if (animator.GetCurrentAnimatorStateInfo(0)
                .IsName("Attack_BlendTree"))
                return;

            nextAttackTime = Time.time + attackCooldown;

            animator.SetTrigger("Attack");
        }
    }

    private Vector2 GetAttackDirection()
    {
        float x = animator.GetFloat("LastX");
        float y = animator.GetFloat("LastY");

        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            return x > 0 ? Vector2.right : Vector2.left;
        }

        return y > 0 ? Vector2.up : Vector2.down;
    }

    public void Attack()
    {
        if (!isActiveAndEnabled) return;

        Vector2 direction = GetAttackDirection();

        Vector2 attackPosition =
            (Vector2)transform.position
            + direction * attackOffset;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            attackPosition,
            attackRange,
            enemyLayer
        );

        HashSet<EnemyHealth> damagedEnemies = new();

        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth health =
                enemy.GetComponentInParent<EnemyHealth>();

            if (health == null) continue;

            // ★ 추가: 보스 몬스터 확인
            Battle bossBattle =
                health.GetComponentInParent<Battle>();

            // ★ 추가: 보스는 일반 공격 대상에서 제외
            if (bossBattle != null)
            {
                continue;
            }

            // 일반 몬스터 피해 적용 및 중복 공격 방지
            if (damagedEnemies.Add(health))
            {
                health.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (animator == null) return;

        Vector2 direction = Application.isPlaying
            ? GetAttackDirection()
            : Vector2.down;

        Vector2 attackPosition =
            (Vector2)transform.position
            + direction * attackOffset;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, attackPosition);
    }
}