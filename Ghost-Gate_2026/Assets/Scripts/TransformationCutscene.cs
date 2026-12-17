using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TransformationCutscene : MonoBehaviour
{
    public enum EnemyType
    {
        Normal,
        Boss
    }

    [Header("Enemy Type")]
    public EnemyType enemyType = EnemyType.Normal;

    [Header("Characters")]
    public GameObject resident;
    public GameObject waterGhost;

    [Header("Player")]
    public TopDownPlayer playerMovement;
    public PlayerInput playerInput;
    public Rigidbody2D playerRb;
    public PlayerCombat playerCombat;

    [Header("Camera")]
    public Camera mainCamera;

    [Min(1f)]
    public float zoomMultiplier = 1.4f;

    public float zoomDuration = 0.8f;

    [Header("Enemy Components")]
    public Enemy enemyMovement;
    public Battle enemyBattle;
    public EnemyAttack enemyAttack;
    public Rigidbody2D enemyRb;
    public Collider2D enemyCollider;

    [Header("Animation")]
    public Animator enemyAnimator;
    public float transformationDuration = 1.5f;
    public float waitAfterTransformation = 0.5f;

    // BGM 전환 기능
    [Header("BGM Settings")]
    public bool changeBGM = false;
    public AudioSource bgmSource;
    public AudioClip transformationBGM;

    [Min(0f)]
    public float fadeOutDuration = 0.5f;

    [Min(0f)]
    public float fadeInDuration = 1f;

    [Range(0f, 1f)]
    public float bgmVolume = 0.3f;

    private bool hasStarted = false;

    private static readonly int TransformationHash =
        Animator.StringToHash("Transformation");

    public void StartCutscene()
    {
        if (hasStarted) return;

        if (resident == null || waterGhost == null)
        {
            Debug.LogError("주민 또는 몬스터가 연결되지 않았습니다.");
            return;
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("카메라가 연결되지 않았습니다.");
            return;
        }

        hasStarted = true;

        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        float originalSize = mainCamera.orthographicSize;

        float zoomInSize =
            originalSize / Mathf.Max(1f, zoomMultiplier);

        // 플레이어 조작 정지
        if (playerInput != null)
            playerInput.DeactivateInput();

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        // 플레이어 공격 정지
        if (playerCombat != null)
            playerCombat.enabled = false;

        // 몬스터 이동 정지
        if (enemyMovement != null)
            enemyMovement.enabled = false;

        // 보스 턴제 전투 정지
        if (enemyBattle != null)
            enemyBattle.enabled = false;

        // 일반 몬스터 공격 정지
        if (enemyAttack != null)
            enemyAttack.enabled = false;

        if (enemyCollider != null)
            enemyCollider.enabled = false;

        if (enemyRb != null)
        {
            enemyRb.linearVelocity = Vector2.zero;
            enemyRb.simulated = false;
        }

        // BGM 전환 가능 여부 확인
        bool canChangeBGM =
            changeBGM &&
            bgmSource != null &&
            transformationBGM != null;

        // 카메라 줌인과 동시에 기존 BGM 감소
        Coroutine fadeOutRoutine = null;

        if (canChangeBGM)
        {
            fadeOutRoutine = StartCoroutine(
                FadeBGM(0f, fadeOutDuration)
            );
        }

        // 카메라 줌인
        yield return StartCoroutine(
            ZoomCamera(originalSize, zoomInSize)
        );

        // 기존 BGM 감소 완료 대기
        if (fadeOutRoutine != null)
        {
            yield return fadeOutRoutine;
        }

        // 주민과 몬스터 위치 일치
        waterGhost.transform.position =
            resident.transform.position;

        // 주민 제거 및 몬스터 즉시 등장
        resident.SetActive(false);
        waterGhost.SetActive(true);

        // 새로운 BGM 재생
        if (canChangeBGM)
        {
            bgmSource.Stop();

            bgmSource.clip = transformationBGM;
            bgmSource.loop = true;
            bgmSource.volume = 0f;

            bgmSource.Play();

            StartCoroutine(
                FadeBGM(bgmVolume, fadeInDuration)
            );
        }

        // 변신 애니메이션 재생
        if (enemyAnimator != null)
        {
            enemyAnimator.Play(
                TransformationHash, 0, 0f
            );
        }

        // 변신 애니메이션 종료 대기
        yield return new WaitForSeconds(
            transformationDuration
        );

        // 변신 후 잠시 대기
        yield return new WaitForSeconds(
            waitAfterTransformation
        );

        // 카메라 원래 크기로 복귀
        yield return StartCoroutine(
            ZoomCamera(zoomInSize, originalSize)
        );

        // 플레이어 이동 재개
        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerInput != null)
            playerInput.ActivateInput();

        // 플레이어 공격 재개
        if (playerCombat != null)
            playerCombat.enabled = true;

        // 몬스터 물리 기능 재개
        if (enemyRb != null)
            enemyRb.simulated = true;

        if (enemyCollider != null)
            enemyCollider.enabled = true;

        // 보스 몬스터 턴제 전투 활성화
        if (enemyBattle != null)
        {
            enemyBattle.enabled =
                (enemyType == EnemyType.Boss);
        }

        // 일반 몬스터 실시간 공격 활성화
        if (enemyAttack != null)
        {
            enemyAttack.enabled =
                (enemyType == EnemyType.Normal);
        }

        // 몬스터 이동 재개
        if (enemyMovement != null)
            enemyMovement.enabled = true;
    }

    // BGM 볼륨 전환
    private IEnumerator FadeBGM(
        float targetVolume,
        float duration
    )
    {
        if (bgmSource == null)
            yield break;

        if (duration <= 0f)
        {
            bgmSource.volume = targetVolume;
            yield break;
        }

        float startVolume = bgmSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            bgmSource.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                t
            );

            yield return null;
        }

        bgmSource.volume = targetVolume;
    }

    private IEnumerator ZoomCamera(float from, float to)
    {
        if (zoomDuration <= 0f)
        {
            mainCamera.orthographicSize = to;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / zoomDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.orthographicSize =
                Mathf.Lerp(from, to, t);

            yield return null;
        }

        mainCamera.orthographicSize = to;
    }
}