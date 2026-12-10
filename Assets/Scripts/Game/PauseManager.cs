using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public bool IsPaused { get; private set; }

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void SetPaused(bool isPaused)
    {
        if (IsPaused == isPaused)
            return;

        IsPaused = isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        GameplayEvents.RaisePauseChanged(isPaused);
    }
}
