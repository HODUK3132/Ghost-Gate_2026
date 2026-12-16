using UnityEngine;

public class Item : MonoBehaviour
{
    // 체크하면 감 아이템으로 처리
    public bool isPersimmon = false;

    [Header("Item Information")]
    public string itemName = "제사 음식";

    [Header("Pickup Effect")]
    public FloatingText floatingTextPrefab;

    public Vector3 textOffset =
        new Vector3(0f, 0.5f, 0f);

    private bool isCollected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            Inventory inventory =
                other.GetComponent<Inventory>();

            if (inventory == null)
            {
                Debug.LogWarning(
                    "Player에 Inventory가 없습니다."
                );

                return;
            }

            isCollected = true;

            if (isPersimmon)
            {
                inventory.AddPersimmon();
            }
            else
            {
                inventory.AddKey();
            }

            ShowPickupText(other.transform);

            Destroy(gameObject);
        }
    }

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

        // ★ 추가: 플레이어 위치를 계속 따라가도록 설정
        floatingText.SetTarget(player, textOffset);
    }
}