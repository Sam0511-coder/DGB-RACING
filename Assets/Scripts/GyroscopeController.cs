using UnityEngine;

public class GyroscopeController : MonoBehaviour
{
    public CarController car;

    [Header("Gyroscope Settings")]
    public float sensitivity = 2f;
    public float deadZone = 0.08f;
    public bool invertSteering = false;

    private float calibrationOffset;
    private bool gyroEnabled;

    private void Start()
    {
        if (car == null)
            car = GetComponent<CarController>();

        gyroEnabled = SystemInfo.supportsGyroscope;

        if (gyroEnabled)
        {
            Input.gyro.enabled = true;
            Calibrate();
        }
        else
        {
            Debug.LogWarning("Gyroscope is not supported.");
        }
    }

    private void Update()
    {
        if (!gyroEnabled || car == null)
            return;

        float tilt = Input.acceleration.x - calibrationOffset;

        if (Mathf.Abs(tilt) < deadZone)
            tilt = 0f;

        float steering = Mathf.Clamp(
            tilt * sensitivity,
            -1f,
            1f
        );

        if (invertSteering)
            steering = -steering;

        car.SetSteering(steering);
    }

    public void Calibrate()
    {
        calibrationOffset = Input.acceleration.x;
    }
}