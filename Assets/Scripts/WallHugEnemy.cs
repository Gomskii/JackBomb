using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class WallHugEnemy : MonoBehaviour
{
  
    public Transform[] waypoints;
    public float speed = 3f;
    public float arrivalThreshold = 0.1f;

    public Transform visualToRotate; 
    public bool faceUsingZ = true; 

    private int currentWaypointIndex = 0;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Rotate mesh child 
        if (visualToRotate == null) visualToRotate = transform;

        // Lock X
        transform.position = new Vector3(0f, transform.position.y, transform.position.z);
        if (waypoints != null && waypoints.Length > 0)
        {
            transform.position = new Vector3(0f, waypoints[0].position.y, waypoints[0].position.z);
        }
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Transform target = waypoints[currentWaypointIndex];
        Vector3 targetPos = new Vector3(0f, target.position.y, target.position.z);

        Vector3 before = transform.position;

        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

        Vector3 after = transform.position;
        Vector3 moveDir = after - before;

        // Face direction of movement
        FaceMoveDirection(moveDir);

        if (Vector3.Distance(transform.position, targetPos) < arrivalThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }

        // Lock X again
        if (transform.position.x != 0f)
        {
            transform.position = new Vector3(0f, transform.position.y, transform.position.z);
        }
    }

    private void FaceMoveDirection(Vector3 moveDir)
    {
        if (visualToRotate == null) return;

        // ignore tiny movement 
        if (moveDir.sqrMagnitude < 0.0000001f) return;

       //y axis rotation
        float z = moveDir.z;
        float y = moveDir.y;
        float axis = faceUsingZ ? z : y;

        if (Mathf.Abs(axis) < 0.0001f) return;
        float targetYaw = axis > 0f ? 0f : 180f;

        Vector3 e = visualToRotate.eulerAngles;
        e.y = targetYaw;
        visualToRotate.eulerAngles = e;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.KillPlayer();
            }
        }
    }
}