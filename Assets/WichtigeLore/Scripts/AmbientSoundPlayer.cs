using System.Collections;
using UnityEngine;

public class AmbientSoundPlayer : MonoBehaviour
{
    public AudioSource audioSource; // Reference to the AudioSource
    public AudioClip[] ambientSounds; // Array of ambient sound clips
    public float minTime = 5f; // Minimum time between sounds
    public float maxTime = 15f; // Maximum time between sounds

    void Start()
    {
        StartCoroutine(PlayRandomSounds());
    }

    private IEnumerator PlayRandomSounds()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));

            if (ambientSounds.Length > 0)
            {
                AudioClip randomClip = ambientSounds[Random.Range(0, ambientSounds.Length)];
                audioSource.clip = randomClip;
                MoveRandomly();
                Debug.Log("Playing sound: " + randomClip.name);
                audioSource.Play();
            }
        }
    }

    void MoveRandomly()
    {
        float range = 200f; // Set the movement range
        Vector3 newPosition = new Vector3(
            Random.Range(-range, range),
            transform.position.y, // Keep the same height
            Random.Range(-range, range)
        );
        transform.position = newPosition;
    }
}
