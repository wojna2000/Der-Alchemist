using UnityEngine;
using FMODUnity;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] EventReference mainMenuMusic;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (Instance != this) Destroy(gameObject); 
    }
    void Start()
    {
        PlayOneShotSFX(mainMenuMusic);
    }

    public void PlayOneShotSFX (EventReference sound)
    {
        Vector3 worldPos = new Vector3(0, 0, 0);
        RuntimeManager.PlayOneShot(sound);
    }
}
