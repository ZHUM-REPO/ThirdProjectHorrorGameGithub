using UnityEngine;

public class DarkWorldController : MonoBehaviour
{
    [SerializeField] private float ambientIntensity = 0.2f; // Lower = darker (0-1)
    [SerializeField] private Color ambientColor = new Color(0.1f, 0.1f, 0.15f); // Dark blue tint
    [SerializeField] private Light directionalLight; // Main light (sun)
    [SerializeField] private float lightIntensity = 0.3f; // Lower = darker
    [SerializeField] private bool enableFog = true;
    [SerializeField] private float fogDensity = 0.05f;
    [SerializeField] private Color fogColor = new Color(0.1f, 0.1f, 0.1f);

    private void Start()
    {
        ApplyDarkWorld();
    }

    public void ApplyDarkWorld()
    {
        // Set ambient lighting (affects all objects)
        RenderSettings.ambientIntensity = ambientIntensity;
        RenderSettings.ambientLight = ambientColor;

        // Dim the main directional light (sun)
        if (directionalLight != null)
        {
            directionalLight.intensity = lightIntensity;
        }
        else
        {
            // Try to find the main light if not assigned
            Light mainLight = Object.FindFirstObjectByType<Light>();
            if (mainLight != null)
            {
                mainLight.intensity = lightIntensity;
            }
        }

        // Add fog for extra darkness effect
        if (enableFog)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.fogColor = fogColor;
        }

        Debug.Log("World is now dark!");
    }

    // Method to return to normal lighting
    public void RestoreNormalLighting()
    {
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.ambientLight = Color.white;

        if (directionalLight != null)
        {
            directionalLight.intensity = 1f;
        }

        RenderSettings.fog = false;
        Debug.Log("Normal lighting restored!");
    }

    // Method to adjust darkness level (0 = completely dark, 1 = normal)
    public void SetDarknessLevel(float level)
    {
        level = Mathf.Clamp01(level); // Ensure value is between 0-1
        RenderSettings.ambientIntensity = level;

        if (directionalLight != null)
        {
            directionalLight.intensity = level;
        }
    }
}