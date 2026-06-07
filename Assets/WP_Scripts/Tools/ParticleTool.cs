using UnityEngine;

public class ParticleTool : MonoBehaviour
{
    ParticleSystem thisSystem;

    private void Start()
    {
        if (gameObject.GetComponent<ParticleSystem>() == null)
        {
            Debug.LogError(gameObject.name + " nie znaleziono particle system, a jest tool dodany!!!");

        }
        else
        {
            thisSystem = gameObject.GetComponent<ParticleSystem>();
        }
    }

    public void StartParticle()
    {
        thisSystem.Play();
    }

    public void StopParticle()
    {
        thisSystem.Stop();
    }
}
