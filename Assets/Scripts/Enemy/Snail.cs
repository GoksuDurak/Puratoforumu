using System;
using UnityEngine;

public class Snail : Enemy
{
    private Rigidbody2D rigidbody2D;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask groundLayer;
    private EnemyDetectionArea enemyDetectionArea;
    [SerializeField] private float deadZone = 0.5f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float obstacleDistance = 0.3f;
    private Collider2D snailCollider;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        snailCollider = GetComponent<Collider2D>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.flipX = true;
        setEnemyName("Sunairu");
        setEnemyHealth(100);
        setEnemyAttack(20);
        setMoveSpeed(4f);
        setDirection(1);
        setEnemyCoolDownTime(2.5f);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    void FixedUpdate()
    {
        if (isDead) return;
        if (enemyDetectionArea != null && enemyDetectionArea.getIsPlayerInside())
        {
            chasePlayer();

            if (detectGround() && !detectObstacle())
            {
                move();
            }
            else
            {
                stopMovement();
            }
        }
        else
        {
            // Patrol
            if (detectGround() && !detectObstacle())
            {
                move();
            }
            else
            {
                changeDirection();

                if (detectGround() && !detectObstacle())
                {
                    move();
                }
                else
                {
                    stopMovement();
                }
            }
        }
    }

    public override void attack()
    {
        if (!canAttack() || isDead) return;

        Player.instance.getDamage(getEnemyAttack(), transform.position);
        startAttackCooldown();
    }

    public override void die()
    {
        if (isDead) return;

        base.die();
        rigidbody2D.linearVelocity = Vector2.zero;
        snailCollider.enabled = false;
        rigidbody2D.simulated = false;
        animator.Play("Snail_Death", 0, 0f);
    }

    public override void changeDirection()
    {
        setDirection(getDirection() * -1);
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    private bool detectObstacle()
    {
        Vector2 origin = snailCollider.bounds.center;
        Vector2 direction = new Vector2(getDirection(), 0);

        float distance = snailCollider.bounds.extents.x + obstacleDistance;

        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, obstacleLayer);

        Debug.DrawRay(origin, direction * distance, Color.yellow);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.attachedRigidbody == rigidbody2D)
                continue;

            if (hit.collider.isTrigger)
                continue;
            
            if (hit.fraction == 0f)
                continue;

            return true;
        }

        return false;
    }

    private bool detectGround()
    {
        Bounds bounds = snailCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x + (bounds.extents.x + 0.1f) * getDirection(),bounds.min.y + 0.2f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.8f, groundLayer);
        Debug.DrawRay(origin, Vector2.down * 0.8f, hit.collider != null ? Color.green : Color.red);

        return hit.collider != null;
    }

    private void chasePlayer()
    {
        float playerX = Player.instance.transform.position.x;
        float snailX = transform.position.x;

        if (Mathf.Abs(playerX - snailX) < deadZone)
        {
            return;
        }
        
        if (playerX > snailX && getDirection() == -1)
        {
            changeDirection();
        }
        else if (playerX < snailX && getDirection() == 1)
        {
            changeDirection();
        } 
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Give damage
            attack();
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            attack();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyDetectionArea area = other.GetComponent<EnemyDetectionArea>();

        if (area != null)
        {
            enemyDetectionArea = area;
        }
    }
}


