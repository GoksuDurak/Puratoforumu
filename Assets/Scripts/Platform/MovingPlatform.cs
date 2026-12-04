using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Vector2 moveDistance = new Vector2(5f, 0f);
    private Vector2	startPosition;
    private Vector2	targetPosition;
    private Rigidbody2D	rigidbody2D;
    private bool movingToTarget = true;
    public Vector2 platformVelocity { get; private set; }
    [Min(0)] public float startOffset = 0f;
    public Rigidbody2D[] offsetObjects;

    void Awake()
    {
        rigidbody2D = transform.GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPosition = rigidbody2D.position;
        targetPosition = startPosition + moveDistance;

        Vector2 spawnPosition = Vector2.MoveTowards(startPosition, targetPosition, startOffset);
        Vector2 offset = spawnPosition - startPosition;

        rigidbody2D.position = spawnPosition;

        foreach (Rigidbody2D obj in offsetObjects)
        {
            if (obj == null) continue;
            if (obj.transform.IsChildOf(transform)) continue;
            obj.position += offset;
        }
    }

   void FixedUpdate()
    {
        Vector2 destination;

        if (movingToTarget)
        {
            destination = targetPosition;
        }
        else
        {
            destination = startPosition;
        }

        Vector2 newPosition = Vector2.MoveTowards(rigidbody2D.position, destination, moveSpeed * Time.fixedDeltaTime);
        platformVelocity = (newPosition - rigidbody2D.position) / Time.fixedDeltaTime;
        rigidbody2D.MovePosition(newPosition);

        if (newPosition == destination)
        {
            movingToTarget = !movingToTarget;
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 pointA = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Vector3 pointB = pointA + (Vector3)moveDistance;
        Vector3 spawnPoint = Vector3.MoveTowards(pointA, pointB, startOffset);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA, pointB);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(pointA, 0.15f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pointB, 0.15f);

        // Platformun başlangıç konumu
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(spawnPoint, 0.2f);
    }

    public MovingPlatformSaveData getSaveData()
    {
        return new MovingPlatformSaveData
        {
            position = rigidbody2D.position,
            movingToTarget = movingToTarget
        };
    }

    public void loadSaveData(MovingPlatformSaveData data)
    {
        rigidbody2D.position = data.position;
        movingToTarget = data.movingToTarget;
        platformVelocity = Vector2.zero;
    }
}
