using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public Talk lockedTalk;

    public bool requirePersimmonDelivery = false;

    [Header("Sound Settings")]
    public AudioSource audioSource;
    public AudioClip doorOpenSound;
    public AudioClip doorCloseSound;

    [Header("Timing Settings")]
    public float enterDelay = 0.5f;
    public float closeDelay = 0.2f;

    private Transform player;
    private bool isUsing = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            prompt.SetActive(true);
            dialogueBox.nearDoor = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);

            if (dialogueBox.nearDoor == this)
                dialogueBox.nearDoor = null;
        }
    }

    public void Use()
    {
        if (player == null) return;
        if (isUsing) return;

        Inventory inventory =
            player.GetComponent<Inventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Player에 Inventory가 없습니다.");
            return;
        }

        // 감 전달 조건 확인
        if (requirePersimmonDelivery &&
            !inventory.hasDeliveredPersimmon)
        {
            if (lockedTalk != null)
                lockedTalk.Say();

            return;
        }

        // 제사 음식 개수 조건 확인
        if (inventory.keys >= needKeys)
        {
            StartCoroutine(EnterDoor());
        }
        else
        {
            if (lockedTalk != null)
                lockedTalk.Say();
        }
    }

    private IEnumerator EnterDoor()
    {
        isUsing = true;

        Transform enteringPlayer = player;

        // 문 열리는 효과음
        if (audioSource != null && doorOpenSound != null)
        {
            audioSource.PlayOneShot(doorOpenSound);
        }

        // 문을 여는 시간
        yield return new WaitForSeconds(enterDelay);

        // 플레이어 이동
        enteringPlayer.position = target.position;

        // 문을 통과한 후 대기
        yield return new WaitForSeconds(closeDelay);

        // 문 닫히는 효과음
        if (audioSource != null && doorCloseSound != null)
        {
            audioSource.PlayOneShot(doorCloseSound);
        }

        // 효과음 중복 재생 방지
        if (doorCloseSound != null)
        {
            yield return new WaitForSeconds(
                doorCloseSound.length
            );
        }

        isUsing = false;
    }
}