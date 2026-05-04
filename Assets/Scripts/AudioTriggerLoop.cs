using UnityEngine;

public class AudioTriggerLoop : MonoBehaviour
{
    [SerializeField] private AudioClip[] audioClips = new AudioClip[3]; // Array of 3 audio clips
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private bool debugMode = true;
    [SerializeField] private float delayBeforeLoop = 3f; // Delay in seconds

    private bool hasTriggered = false;
    private BoxCollider boxCollider;
    private int currentAudioIndex = 0;
    private float triggerTime = 0f;
    private bool hasPlayedFirstAudio = false;
    private bool hasStartedLoop = false;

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

        // Get or create AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Configure AudioSource
        audioSource.loop = false;

        if (debugMode)
        {
            Debug.Log($"Audio Border Trigger ready on '{gameObject.name}' - Ready to play first audio, then loop all after {delayBeforeLoop} seconds");
        }
    }

    // Triggered when player enters the invisible collider
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.name.Contains("Player"))
        {
            if (!hasTriggered)
            {
                hasTriggered = true;
                triggerTime = Time.time;
                currentAudioIndex = 0;
                hasPlayedFirstAudio = false;
                hasStartedLoop = false;

                if (debugMode)
                {
                    Debug.Log($"Audio trigger started on border: {gameObject.name}");
                }

                PlayFirstAudio();
            }
        }
    }

    private void PlayFirstAudio()
    {
        if (audioClips[0] == null)
        {
            if (debugMode)
            {
                Debug.LogWarning($"First audio clip is missing!");
            }
            return;
        }

        audioSource.clip = audioClips[0];
        audioSource.Play();
        hasPlayedFirstAudio = true;

        if (debugMode)
        {
            Debug.Log($"Playing first audio: {audioClips[0].name}");
        }
    }

    private void PlayNextAudio()
    {
        if (currentAudioIndex >= audioClips.Length || audioClips[currentAudioIndex] == null)
        {
            if (debugMode)
            {
                Debug.LogWarning($"Audio clip at index {currentAudioIndex} is missing!");
            }
            return;
        }

        audioSource.clip = audioClips[currentAudioIndex];
        audioSource.Play();

        if (debugMode)
        {
            Debug.Log($"Playing audio {currentAudioIndex + 1} of {audioClips.Length}: {audioClips[currentAudioIndex].name}");
        }

        currentAudioIndex++;

        // If we've played all clips, loop back to the start
        if (currentAudioIndex >= audioClips.Length)
        {
            currentAudioIndex = 0;
        }
    }

    private void Update()
    {
        if (!hasTriggered)
            return;

        // Wait for delay before starting the loop
        if (hasPlayedFirstAudio && !hasStartedLoop)
        {
            if (Time.time - triggerTime >= delayBeforeLoop)
            {
                hasStartedLoop = true;
                currentAudioIndex = 0;

                if (debugMode)
                {
                    Debug.Log($"Delay finished, starting audio loop: {gameObject.name}");
                }

                PlayNextAudio();
            }
        }

        // Check if current audio has finished playing and keep looping indefinitely
        if (hasStartedLoop && !audioSource.isPlaying)
        {
            PlayNextAudio();
        }
    }

    // Public method to stop the loop
    public void StopLoop()
    {
        hasTriggered = false;
        hasPlayedFirstAudio = false;
        hasStartedLoop = false;
        audioSource.Stop();

        if (debugMode)
        {
            Debug.Log($"Audio loop stopped on border: {gameObject.name}");
        }
    }

    // Public method to restart the loop from the beginning
    public void RestartLoop()
    {
        hasTriggered = false;
        hasPlayedFirstAudio = false;
        hasStartedLoop = false;
        audioSource.Stop();
        hasTriggered = true;
        triggerTime = Time.time;
        currentAudioIndex = 0;
        PlayFirstAudio();

        if (debugMode)
        {
            Debug.Log($"Audio loop restarted on border: {gameObject.name}");
        }
    }
}