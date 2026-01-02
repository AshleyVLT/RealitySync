using UnityEngine;

public class CarLightsController : MonoBehaviour
{
    [Header("Headlights 🔦")]
    public Light leftHeadlight;
    public Light rightHeadlight;

    [Header("High Beams 🚀")]
    public float lowBeamIntensity = 2f;
    public float highBeamIntensity = 4f;
    public float lowBeamRange = 40f;
    public float highBeamRange = 80f;

    [Header("Rear Lights 🔴")]
    public Light leftRearLight;
    public Light rightRearLight;
    public float rearLightIntensity = 1.5f;

    [Header("Brake Lights 🛑")]
    public Light leftBrakeLight;
    public Light rightBrakeLight;
    public float brakeLightIntensity = 4f;

    private bool lightsOn = false;
    private bool highBeams = false;

    void Start()
    {
        ApplyLights();
    }

    void Update()
    {
        // L = allumer / éteindre phares
        if (Input.GetKeyDown(KeyCode.L))
        {
            lightsOn = !lightsOn;
            ApplyLights();
        }

        // K = plein phares
        if (lightsOn && Input.GetKeyDown(KeyCode.K))
        {
            highBeams = !highBeams;
            ApplyLights();
        }

        HandleBrakeLights();
    }

    // ================= APPLY =================
    void ApplyLights()
    {
        if (!lightsOn)
        {
            SetLight(leftHeadlight, false);
            SetLight(rightHeadlight, false);
            SetLight(leftRearLight, false);
            SetLight(rightRearLight, false);
            SetLight(leftBrakeLight, false);
            SetLight(rightBrakeLight, false);
            return;
        }

        // feux avant
        SetLight(leftHeadlight, true);
        SetLight(rightHeadlight, true);

        float intensity = highBeams ? highBeamIntensity : lowBeamIntensity;
        float range = highBeams ? highBeamRange : lowBeamRange;

        leftHeadlight.intensity = intensity;
        rightHeadlight.intensity = intensity;
        leftHeadlight.range = range;
        rightHeadlight.range = range;

        // feux arrière
        SetLight(leftRearLight, true);
        SetLight(rightRearLight, true);
        leftRearLight.intensity = rearLightIntensity;
        rightRearLight.intensity = rearLightIntensity;
    }

    // ================= BRAKE =================
    void HandleBrakeLights()
    {
        bool braking = Input.GetKey(KeyCode.Space);

        if (!lightsOn)
        {
            SetLight(leftBrakeLight, false);
            SetLight(rightBrakeLight, false);
            return;
        }

        SetLight(leftBrakeLight, braking);
        SetLight(rightBrakeLight, braking);

        if (braking)
        {
            leftBrakeLight.intensity = brakeLightIntensity;
            rightBrakeLight.intensity = brakeLightIntensity;
        }
    }

    void SetLight(Light l, bool state)
    {
        if (l) l.enabled = state;
    }
}
