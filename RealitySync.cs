using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleCarController : MonoBehaviour
{
    [Header("WheelColliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Visuals")]
    public Transform frontLeftVisual;
    public Transform frontRightVisual;
    public Transform rearLeftVisual;
    public Transform rearRightVisual;

    [Header("Engine")]
    public float motorPower = 1500f;
    public float maxSpeed = 180f;

    [Header("Automatic Gears (speed based)")]
    public float[] gearSpeedLimits = { 30f, 60f, 100f, 140f, 180f };
    public float[] gearMultipliers = { 3.5f, 2.5f, 1.8f, 1.2f, 0.9f };

    [Header("Brakes")]
    public float brakePower = 4000f;
    public float handbrakePower = 9000f;

    [Header("Steering")]
    public float maxSteerAngle = 30f;

    [Header("Stability")]
    public float downForce = 50f;

    private Rigidbody rb;
    private float inputV;
    private float inputH;
    private int currentGear = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.drag = 0.3f;
        rb.angularDrag = 2f;
        rb.centerOfMass = new Vector3(0, -0.6f, 0);
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        inputV = Input.GetAxis("Vertical");
        inputH = Input.GetAxis("Horizontal");

        UpdateWheel(frontLeft, frontLeftVisual);
        UpdateWheel(frontRight, frontRightVisual);
        UpdateWheel(rearLeft, rearLeftVisual);
        UpdateWheel(rearRight, rearRightVisual);
    }

    void FixedUpdate()
    {
        HandleGears();
        HandleMotor();
        HandleSteering();
        HandleBrakes();
        ApplyDownforce();
    }

    // ================= GEARS =================
    void HandleGears()
    {
        float speed = rb.velocity.magnitude * 3.6f;

        for (int i = 0; i < gearSpeedLimits.Length; i++)
        {
            if (speed < gearSpeedLimits[i])
            {
                currentGear = i;
                break;
            }
        }
    }

    // ================= MOTOR =================
    void HandleMotor()
    {
        rearLeft.motorTorque = 0f;
        rearRight.motorTorque = 0f;

        if (inputV <= 0.1f) return;

        float speed = rb.velocity.magnitude * 3.6f;
        if (speed >= maxSpeed) return;

        float torque = motorPower * gearMultipliers[currentGear];

        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;
    }

    // ================= STEERING =================
    void HandleSteering()
    {
        float steer = inputH * maxSteerAngle;
        frontLeft.steerAngle = steer;
        frontRight.steerAngle = steer;
    }

    // ================= BRAKES =================
    void HandleBrakes()
    {
        bool brake = Input.GetKey(KeyCode.Space);
        bool handbrake = Input.GetKey(KeyCode.LeftShift);

        frontLeft.brakeTorque = brake ? brakePower : 0f;
        frontRight.brakeTorque = brake ? brakePower : 0f;

        if (handbrake)
        {
            rearLeft.brakeTorque = handbrakePower;
            rearRight.brakeTorque = handbrakePower;
        }
        else
        {
            rearLeft.brakeTorque = brake ? brakePower : 0f;
            rearRight.brakeTorque = brake ? brakePower : 0f;
        }
    }

    // ================= DOWNFORCE =================
    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downForce * rb.velocity.magnitude);
    }

    // ================= WHEEL VISUAL =================
    void UpdateWheel(WheelCollider col, Transform visual)
    {
        if (!col || !visual) return;

        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        visual.position = pos;
        visual.rotation = rot;
    }
}
