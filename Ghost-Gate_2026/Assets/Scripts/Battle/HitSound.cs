using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HitSound : MonoBehaviour
{
    public static HitSound Instance { get; private set; }

    [Header("Audio")]
    public AudioSource audioSource;

    private void Awake()
    {
        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public static void Play()
    {
        if (Instance == null) return;
        if (Instance.audioSource == null) return;
        if (Instance.audioSource.clip == null) return;

        Instance.audioSource.PlayOneShot(
            Instance.audioSource.clip
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}