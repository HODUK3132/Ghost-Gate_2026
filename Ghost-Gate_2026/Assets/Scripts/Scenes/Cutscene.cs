using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cutscene : MonoBehaviour
{
    [Header("Cutscene")]
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;

    // ★ 추가: 종이 넘기기 효과음
    [Header("Page Turn Sound")]
    public AudioSource pageTurnSource;

    private int index = 0;

    void Start()
    {
        Time.timeScale = 1f;
        Show();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            index += 1;

            if (index < lines.Length)
            {
                Show();
            }
            else
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    void Show()
    {
        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;

        if (lines[index].portrait != null)
        {
            // ★ 추가: 이미지 변경 여부 확인
            bool imageChanged =
                picture.sprite != lines[index].portrait;

            picture.sprite = lines[index].portrait;

            // ★ 추가: 이미지가 변경될 때만 효과음 재생
            if (index > 0 && imageChanged)
            {
                PlayPageTurnSound();
            }
        }
    }

    // ★ 추가: 종이 넘기기 효과음 재생
    private void PlayPageTurnSound()
    {
        if (pageTurnSource == null) return;
        if (pageTurnSource.clip == null) return;

        pageTurnSource.PlayOneShot(
            pageTurnSource.clip
        );
    }
}