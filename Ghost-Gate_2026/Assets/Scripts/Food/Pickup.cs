using UnityEngine;
using UnityEngine.Events;

public class Pickup : MonoBehaviour
{
    public UnityEvent onPick;

    // ★ 추가: 아이템 이름
    [Header("Item Information")]
    public string itemName = "음식";

    // ★ 추가: 획득 텍스트 설정
    [Header("Pickup Effect")]
    public FloatingText floatingTextPrefab;

    public Vector3 textOffset =
        new Vector3(0f, 0.5f, 0f);

    // ★ 추가: 중복 획득 방지
    private bool isCollected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            // 기존 아이템 획득 이벤트
            onPick?.Invoke();

            // ★ 추가: 획득 텍스트 표시
            ShowPickupText(other.transform);

            Destroy(gameObject);
        }
    }

    // ★ 추가: 획득 텍스트 생성
    private void ShowPickupText(Transform player)
    {
        if (floatingTextPrefab == null) return;

        Vector3 spawnPosition =
            player.position + textOffset;

        FloatingText floatingText = Instantiate(
            floatingTextPrefab,
            spawnPosition,
            Quaternion.identity
        );

        floatingText.SetText(
            itemName + " 획득 +1"
        );

        // 플레이어 위치 추적
        floatingText.SetTarget(player, textOffset);
    }
}