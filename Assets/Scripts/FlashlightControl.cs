using Unity.Cinemachine;
using UnityEngine;

public class FlashlightControl : MonoBehaviour
{
    public Light flashlight; // The Point Light component
    public Transform cameraTransform; // The camera transform

    private CinemachineCamera cinemachineCamera;

    void Start()
    {
        // Find the flashlight if not assigned
        if (flashlight == null)
        {
            flashlight = GetComponent<Light>();
            if (flashlight == null)
            {
                flashlight = FindFirstObjectByType<Light>();
            }
        }

        // Find the camera if not assigned
        if (cameraTransform == null)
        {
            cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
            if (cinemachineCamera != null)
            {
                cameraTransform = cinemachineCamera.transform;
            }
        }

        if (flashlight == null)
        {
            Debug.LogError("Flashlight (Point Light) not found!");
        }

        if (cameraTransform == null)
        {
            Debug.LogError("Camera transform not found!");
        }
    }

    void Update()
    {
        if (flashlight == null || cameraTransform == null)
            return;

        // Position the flashlight at the camera position
        flashlight.transform.position = cameraTransform.position;

        // Point the flashlight in the direction the camera is looking
        flashlight.transform.rotation = cameraTransform.rotation;
    }
}