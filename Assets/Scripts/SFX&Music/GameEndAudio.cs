using UnityEngine;

public class GameEndAudio : MonoBehaviour
{
    [SerializeField] private AudioSource victoryAudio;
    [SerializeField] private AudioSource gameOverAudio;
    [SerializeField] private AudioSource gameplayAudio;

    public void PlayVictoryMusic()
    {
        if (gameplayAudio != null)
        { Debug.Log(gameplayAudio.gameObject.name);
        gameplayAudio.Stop();
    }

        if (victoryAudio != null)
            victoryAudio.Play();
    }
    public void PlayGameOverMusic()
    {
        if (gameplayAudio != null)
            gameplayAudio.Stop();

        if (gameOverAudio != null)
            gameOverAudio.Play();
    }
}