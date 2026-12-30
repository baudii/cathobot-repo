using UnityEngine;

public class LevelAudio : MonoBehaviour, ILevelStartHandler
{
    bool started;

    void Start()
    {
        if (!started && AudioManager.mngr != null)
            AudioManager.mngr.SetSafeZonePitch(true);
    }

    public void OnLevelStarted()
    {
        started = true;
        if (AudioManager.mngr != null)
            AudioManager.mngr.SetSafeZonePitch(false);
    }
}
