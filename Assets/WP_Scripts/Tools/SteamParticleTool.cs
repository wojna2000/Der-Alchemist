using UnityEngine;

public class SteamParticleTool : ParticleTool
{
    [SerializeField] PotionHandler potionHandler;
    public void CheckParticlePlayingOnReleasing()
    {
        if(thisSystem.isPlaying)
        {
            thisSystem.Stop();
            potionHandler.potionObject.potionSteamParticleSystem.Play();
        }
    }
    public void CheckParticlePlayingOnRetrutning()
    {
        if(potionHandler.potionObject.potionSteamParticleSystem.isPlaying)
        {
            thisSystem.Play();
        }
    }
}
