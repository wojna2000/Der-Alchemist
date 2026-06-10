using UnityEngine;

public class ParticleTool : MonoBehaviour
{
    protected ParticleSystem thisSystem;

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

    public virtual void StartParticle()
    {
        thisSystem.Play();
    }

    public virtual void StopParticle()
    {
        thisSystem.Stop();
    }
}
