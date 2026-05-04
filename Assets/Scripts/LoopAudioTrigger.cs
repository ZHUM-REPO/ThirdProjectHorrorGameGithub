using UnityEngine;

/// <summary>
/// AudioTrigger - Plays audio on loop when the player enters a box collider trigger area
/// 
/// Setup Instructions:
/// 1. Create an empty GameObject and add this script to it
/// 2. Add a BoxCollider component and set "Is Trigger" to true
/// 3. Assign an AudioClip to the audioClip field in the Inspector
/// 4. Tag the player object with "Player" (or modify the tag check below)
/// 5. Adjust the audio volume as needed
/// </summary>

public class AudioTrigger : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private float volume = 1f;

    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "Player";

    private AudioSource audioSource;
    private bool isPlayerInTrigger = false;

    private void Start()
    {
        // Create an AudioSource component if one doesn't exist
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Configure the AudioSource for looping
        audioSource.clip = audioClip;
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider collision)
    {
        // Check if the object entering is the player
        if (collision.CompareTag(playerTag))
        {
            if (!isPlayerInTrigger)
            {
                isPlayerInTrigger = true;
                audioSource.Play();
                Debug.Log("Audio started playing on loop");
            }
        }
    }

    private void OnTriggerExit(Collider collision)
    {

    }

    /// <summary>
    /// Allows you to change the volume at runtime
    /// </summary>
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }

    /// <summary>
    /// Manually stop the audio
    /// </summary>
    public void StopAudio()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            isPlayerInTrigger = false;
        }
    }

    /// <summary>
    /// Manually start the audio
    /// </summary>
    public void PlayAudio()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
            isPlayerInTrigger = true;
        }
    }
}