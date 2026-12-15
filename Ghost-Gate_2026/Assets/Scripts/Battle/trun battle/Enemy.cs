using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;

    private Rigidbody2D rb;
    private EnemyAttack enemyAttack;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyAttack = GetComponent<EnemyAttack>();
    }

    void Update()
    {
        if (player == null) return;

        Vector2 toPlayer =
            player.position - transform.position;

        // 대화 중 또는 추적 범위 밖
        if ((dialogueBox != null && dialogueBox.isOpen)
            || toPlayer.magnitude > chaseRange)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 일반 몬스터의 공격 범위 진입
        else if (enemyAttack != null &&
                 enemyAttack.isActiveAndEnabled &&
                 enemyAttack.IsPlayerInRange())
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 플레이어 추적
        else
        {
            rb.linearVelocity =
                toPlayer.normalized * moveSpeed;
        }
    }
}