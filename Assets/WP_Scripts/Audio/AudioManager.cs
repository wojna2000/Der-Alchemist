using UnityEngine;
using FMODUnity;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (Instance != this) Destroy(gameObject); 
    }

    public void PlayOneShotSFX (EventReference sound)
    {
        Vector3 worldPos = new Vector3(0, 0, 0);
        RuntimeManager.PlayOneShot(sound);
    }
}
