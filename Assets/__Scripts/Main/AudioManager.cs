using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] float pitchInSafeZone, normalPitch;
    [SerializeField] AudioSource src;

    public static AudioManager mngr;

    SpriteRenderer sr;
    void Awake()
    {
        if (mngr != null && mngr.src.clip == src.clip)
            Destroy(gameObject);
        else
        {
            if (mngr != null)
                Destroy(mngr.gameObject);
            mngr = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void SetSafeZonePitch(bool inSafeZone)
    {
        src.pitch = inSafeZone ? pitchInSafeZone : normalPitch;
    }
}
