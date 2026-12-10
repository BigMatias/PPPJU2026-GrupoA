using UnityEngine;

public class MusicController : MonoBehaviour
{
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip ambienceLoop;

    private void Start()
    {
        if (backgroundMusic != null)
            AudioEvents.RaisePlayMusic(backgroundMusic);

        if (ambienceLoop != null)
            AudioEvents.RaisePlayLoopedSFX(ambienceLoop);
    }

    private void OnDestroy()
    {
        AudioEvents.RaiseStopMusic();
        AudioEvents.RaiseStopLoopedSFX();
    }
}
