using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [Header("Text")]
    public TMP_Text textMesh;

    [Header("Animation Settings")]
    public float moveDistance = 0.5f;
    public float duration = 1.5f;

    [Range(0f, 1f)]
    public float fadeStart = 0.4f;

    private Vector3 startPosition;
    private Color originalColor;
    private float elapsedTime;

    // ★ 추가: 따라갈 대상 및 위치
    private Transform followTarget;
    private Vector3 followOffset;

    private void Awake()
    {
        if (textMesh == null)
            textMesh = GetComponent<TMP_Text>();

        startPosition = transform.position;

        if (textMesh != null)
            originalColor = textMesh.color;
    }

    public void SetText(string message)
    {
        if (textMesh != null)
            textMesh.text = message;
    }

    // ★ 추가: 플레이어 추적 대상 설정
    public void SetTarget(Transform target, Vector3 offset)
    {
        followTarget = target;
        followOffset = offset;
    }

    // ★ 수정: 플레이어 이동 이후 텍스트 위치 갱신
    private void LateUpdate()
    {
        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(
            elapsedTime / Mathf.Max(0.01f, duration)
        );

        // ★ 추가: 플레이어의 현재 위치 추적
        if (followTarget != null)
        {
            startPosition =
                followTarget.position + followOffset;
        }

        // 위쪽으로 이동
        transform.position =
            startPosition
            + Vector3.up * moveDistance * t;

        // 서서히 투명해짐
        if (textMesh != null)
        {
            float fade = Mathf.InverseLerp(
                fadeStart, 1f, t
            );

            Color color = originalColor;

            color.a = originalColor.a * (1f - fade);

            textMesh.color = color;
        }

        // 연출 종료 후 제거
        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}