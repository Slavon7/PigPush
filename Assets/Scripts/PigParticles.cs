using UnityEngine;

public class PigParticles : MonoBehaviour
{
    private ParticleSystem particles;

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        particles.Stop();
    }

    public void StartParticles()
    {
        if (!particles.isPlaying)
            particles.Play();
    }

    public void StopParticles()
    {
        if (particles.isPlaying)
            particles.Stop();
    }
}