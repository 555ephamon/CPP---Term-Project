
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    private AudioSource audioSource;

    [Header("Sound Effects")]
    [Header("Running")]
    [SerializeField] private AudioSource runAudioSource;
    [SerializeField] private AudioClip runSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip meleeSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayJumpSound()
    {
        if (jumpSound != null)
            audioSource.PlayOneShot(jumpSound, 0.4f);
    }

    public void PlayHurtSound()
    {
        if (hurtSound != null)
            audioSource.PlayOneShot(hurtSound, 0.4f);
    }

    public void PlayShootSound()
    {
        if (shootSound != null)
            audioSource.PlayOneShot(shootSound, 0.4f);
    }

    public void PlayMeleeSound()
    {
        if (meleeSound != null)
            audioSource.PlayOneShot(meleeSound, 0.1f);
    }
    public void PlayRunSound()
    {
        if (runSound != null && runAudioSource != null && !runAudioSource.isPlaying)
        {
            runAudioSource.clip = runSound;
            runAudioSource.volume = 0.4f;
            runAudioSource.loop = true;
            runAudioSource.pitch = 1.4f;
            runAudioSource.Play();
        }
    }

    public void StopRunSound()
    {
        if (runAudioSource != null && runAudioSource.isPlaying)
        {
            runAudioSource.Stop();
        }
    }
}
