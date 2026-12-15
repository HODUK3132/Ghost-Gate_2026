using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int attackDamage = 10;
    public float attackRange = 1.0f;
    public float attackCooldown = 1.5f;

    [Header("References")]
    public Transform player;
    public PlayerStats playerStats;
    public DialogueBox dialogueBox;

    // ★ 추가: 공격 애니메이션
    [Header("Animation")]
    public Animator animator;

    private float nextAttackTime;

    // ★ 추가: 공격 상태 및 중복 피해 방지
    private bool isAttacking;
    private bool hasHit;

    public bool IsPlayerInRange()
    {
        if (player == null) return false;

        return Vector2.Distance(
            transform.position,
            player.position
        ) <= attackRange;
    }

    private void Update()
    {
        if (player == null || playerStats == null) return;
        if (animator == null) return;
        if (Time.timeScale <= 0f) return;

        if (dialogueBox != null && dialogueBox.isOpen)
            return;

        // ★ 추가: 공격 중 중복 실행 방지
        if (isAttacking) return;

        if (IsPlayerInRange() &&
            Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    private void Attack()
    {
        isAttacking = true;
        hasHit = false;

        // ★ 추가: 공격 애니메이션 실행
        animator.SetTrigger("Attack");
    }

    // ★ 추가: 타격 프레임에서 실행
    public void DealDamage()
    {
        if (!isActiveAndEnabled) return;
        if (!isAttacking || hasHit) return;
        if (playerStats == null) return;
        if (Time.timeScale <= 0f) return;

        if (dialogueBox != null && dialogueBox.isOpen)
            return;

        hasHit = true;

        if (IsPlayerInRange())
        {
            playerStats.Damage(attackDamage);

            Debug.Log("몬스터 공격: " + attackDamage);
        }
    }

    // ★ 추가: 공격 애니메이션 종료
    public void EndAttack()
    {
        isAttacking = false;
        nextAttackTime = Time.time + attackCooldown;
    }

    // ★ 추가: 비활성화 시 공격 상태 초기화
    private void OnDisable()
    {
        isAttacking = false;
        hasHit = false;
    }
}