
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Engine")]
    public float acceleration = 25f;
    public float reversePower = 12f;
    public float maxSpeed = 55f;
    public float brakePower = 35f;

    [Header("Steering")]
    public float steeringPower = 100f;
    public float grip = 5f;

    private Rigidbody rb;
    private float throttle;
    private float steering;
    private bool braking;

    public float Speed
    {
        get { return rb.velocity.magnitude * 3.6f; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    void Update()
    {
        if (!Application.isMobilePlatform)
        {
            throttle = Input.GetAxisRaw("Vertical");
            steering = Input.GetAxisRaw("Horizontal");
            braking = Input.GetKey(KeyCode.Space);
        }
    }

    void FixedUpdate()
    {
        Vector3 localVelocity =
            transform.InverseTransformDirection(rb.velocity);

        if (throttle > 0f && Speed < maxSpeed)
        {
            rb.AddForce(
                transform.forward * throttle * acceleration,
                ForceMode.Acceleration);
        }

        if (throttle < 0f)
        {
            rb.AddForce(
                transform.forward * throttle * reversePower,
                ForceMode.Acceleration);
        }

        if (braking && rb.velocity.sqrMagnitude > 0.1f)
        {
            rb.AddForce(
                -rb.velocity.normalized * brakePower,
                ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(Speed / 10f);

        rb.AddTorque(
            Vector3.up * steering * steeringPower *
            speedFactor * Mathf.Sign(localVelocity.z),
            ForceMode.Acceleration);

        Vector3 sideVelocity = transform.right * localVelocity.x;

        rb.AddForce(-sideVelocity * grip, ForceMode.Acceleration);
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value)
    {
        steering = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(bool value)
    {
        braking = value;
    }
}
