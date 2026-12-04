using UnityEngine;

public class EnemyDetectionArea : MonoBehaviour
{
    private BoxCollider2D boxCollider2D;
    private bool isPlayerInside = false;
    private float maxHeight;

    void Awake()
    {
        boxCollider2D = gameObject.GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        maxHeight = Player.instance.getMaxJumpHeight();
        resizeBoxCollider();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void resizeBoxCollider()
    {
        float boxCollider2DWidth = boxCollider2D.size.x;
        float boxCollider2DHeight = boxCollider2D.size.y;

        boxCollider2D.size = new Vector2(boxCollider2DWidth, maxHeight);
        float heightDifference = maxHeight - boxCollider2DHeight;
        // get x and y axis and add height different diveded by 2 // yukarı kaydır kısaca
        boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, boxCollider2D.offset.y + heightDifference / 2f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }

    public bool getIsPlayerInside()
    {
        return isPlayerInside;
    }
}
