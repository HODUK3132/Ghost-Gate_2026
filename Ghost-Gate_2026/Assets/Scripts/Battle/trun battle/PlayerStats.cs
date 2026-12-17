using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;

    [Header("Hit Effect")]
    public HitEffect hitEffect;

    void Start()
    {
        Time.timeScale = 1f;

        if (hitEffect == null)
            hitEffect = GetComponent<HitEffect>();

        Refresh();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        bool q = Keyboard.current.qKey.wasPressedThisFrame;

        if (q && GameData.potions > 0 && Time.timeScale > 0f)
        {
            GameData.potions -= 1;
            AddHp(3);
        }
    }

    public void Refresh()
    {
        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;

        statText.text = a + b + "\n음식 " + GameData.potions;
    }

    public void AddHp(int amount)
    {
        GameData.hp += amount;

        if (GameData.hp > GameData.maxHp)
        {
            GameData.hp = GameData.maxHp;
        }

        Refresh();
    }

    public void AddAttack(int amount)
    {
        GameData.attack += amount;
        Refresh();
    }

    public void AddPotion(int amount)
    {
        GameData.potions += amount;
        Refresh();
    }

    public void Damage(int amount)
    {
        GameData.hp -= amount;

        Refresh();

        // ★ 추가: 공통 피격음 재생
        if (amount > 0)
        {
            HitSound.Play();
        }

        // 플레이어 피격 이펙트
        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        if (GameData.hp <= 0)
        {
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
        }
    }

    public void Restart()
    {
        GameData.Reset();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}