
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleWaypointBot : MonoBehaviour
{
    public Transform[] waypoints;
    public float acceleration = 18f;
    public float maxSpeed = 35f;
    public float turnSpeed = 3f;
    public float reachDistance = 8f;

    private Rigidbody rb;
    private int currentWaypoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypoint];

        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < reachDistance)
        {
            currentWaypoint =
                (currentWaypoint + 1) % waypoints.Length;
            return;
        }

        Vector3 desiredDirection = direction.normalized;

        float angle = Vector3.SignedAngle(
            transform.forward,
            desiredDirection,
            Vector3.up
        );

        float steering = Mathf.Clamp(angle / 45f, -1f, 1f);

        rb.AddTorque(
            Vector3.up * steering * turnSpeed,
            ForceMode.Acceleration
        );

        if (rb.velocity.magnitude < maxSpeed / 3.6f)
        {
            rb.AddForce(
                transform.forward * acceleration,
                ForceMode.Acceleration
            );
        }
    }
}
