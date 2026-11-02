using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    public AudioClip impact;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // How hard did the ball hit something? (speed in metres per second)
        float hitSpeed = collision.relativeVelocity.magnitude;

        // Really tiny taps (like rolling along the floor) are too small to hear, so skip them
        if (hitSpeed < 0.1f) return;

        // Harder hit = louder sound. Mathf.Clamp01 keeps the volume between 0 and 1.
        audioSource.volume = Mathf.Clamp01(hitSpeed / 4f);

        // Start the sound again from the beginning, so you hear EVERY bounce
        audioSource.clip = impact;
        audioSource.Play();
    }
}
