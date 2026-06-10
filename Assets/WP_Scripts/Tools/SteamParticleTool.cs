using UnityEngine;

public class SteamParticleTool : ParticleTool
{
    [SerializeField] PotionHandler potionHandler;
    public void CheckParticlePlayingOnReleasing()
    {
        if(thisSystem.isPlaying)
        {

        }
    }
}
