using UnityEngine;

public class AudioTriggerObject : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private bool playOnce = true;
    [SerializeField] private bool debugMode = true; // Shows when trigger is entered

    private bool hasPlayed = false;
    private BoxCollider boxCollider;

    private void Start()
    {
        // Get or create BoxCollider
        boxCollider = GetComponent<BoxCollider>();
        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider>();
        }

        // Make sure it's a trigger (allows passing through)
        boxCollider.isTrigger = true;

        // Remove any rigidbody that might block passage
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // Make it kinematic so it doesn't interfere
        }

        // Get or create AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Assign audio clip
        if (audioClip != null)
        {
            audioSource.clip = audioClip;
        }

        if (debugMode)
        {
            Debug.Log($"Audio Border Trigger ready on '{gameObject.name}' - BoxCollider is trigger: {boxCollider.isTrigger}");
        }
    }

    // Triggered when player enters the invisible collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if it's the player
        if (other.CompareTag("Player") || other.name.Contains("Player"))
        {
            TriggerAudio(other.gameObject);
        }
    }

    // Triggered when player is inside the collider
    private void OnTriggerStay(Collider other)
    {
        // Optional: uncomment if you want continuous triggering while inside
        // if (other.CompareTag("Player") || other.name.Contains("Player"))
        // {
        //     TriggerAudio(other.gameObject);
        // }
    }

    // Triggered when player exits the collider
    private void OnTriggerExit(Collider other)
    {
        if (debugMode && (other.CompareTag("Player") || other.name.Contains("Player")))
        {
            Debug.Log($"Player exited border trigger: {gameObject.name}");
        }
    }

    private void TriggerAudio(GameObject player)
    {
        if (audioSource == null || audioClip == null)
        {
            Debug.LogWarning("AudioSource or AudioClip is missing!");
            return;
        }

        // Don't play if already played and playOnce is enabled
        if (playOnce && hasPlayed)
        {
            return;
        }

        audioSource.PlayOneShot(audioClip);
        hasPlayed = true;

        if (debugMode)
        {
            Debug.Log($"Audio triggered by crossing border: {gameObject.name}");
        }
    }

    // Public method to reset the trigger (allows audio to play again)
    public void ResetTrigger()
    {
        hasPlayed = false;
        if (debugMode)
        {
            Debug.Log($"Border trigger reset: {gameObject.name}");
        }
    }

    // Public method to disable/enable the trigger
    public void SetTriggerActive(bool active)
    {
        if (boxCollider != null)
        {
            boxCollider.enabled = active;
        }
    }
}