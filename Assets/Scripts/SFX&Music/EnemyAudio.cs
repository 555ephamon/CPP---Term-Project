using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyAudio : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip attackSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayHurtSound()
    {
        if (hurtSound != null)
            audioSource.PlayOneShot(hurtSound);
    }

    public void PlayDeathSound()
    {
        if (deathSound != null)
            audioSource.PlayOneShot(deathSound, 0.5f);
    }
    public void PlayAttackSound()
    {
        if (attackSound != null)
            audioSource.PlayOneShot(attackSound, 0.4f);
    }
}