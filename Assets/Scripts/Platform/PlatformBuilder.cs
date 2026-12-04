using UnityEngine;

public class PlatformBuilder : MonoBehaviour
{
    public Sprite leftTopTile;
    public Sprite rightBottomTile;
    public Sprite middleTopTile;
    public Sprite middleBottomTile;
    public Sprite rightTopTile;
    public Sprite leftBottomTile;
    public Sprite middleLeftTile;
    public Sprite middleRightTile;
    public Sprite origin;
    [Min(2)] public int platformWidth = 3;
    private int platformHeight = 3;
    public Transform  tileContainer;

    void Start()
    {
        generatePlatform();
    }

    private void buildPlatform()
    {
        for (int i = 0; i < platformHeight; i++)
        {
            for (int j = 0; j < platformWidth; j++)
            {
                GameObject tile = new GameObject("Tile");
                tile.transform.SetParent(tileContainer, false);
                SpriteRenderer spriteRenderer = tile.AddComponent<SpriteRenderer>();

                if (i == 0 && j == 0)
                {
                    spriteRenderer.sprite = leftTopTile;
                } 
                else if (i == platformHeight - 1 && j == platformWidth - 1)
                {
                    spriteRenderer.sprite = rightBottomTile;
                }
                else if (i == platformHeight - 1 && j == 0)
                {
                    spriteRenderer.sprite = leftBottomTile;
                }
                else if (i == 0 && j == platformWidth - 1)
                {
                    spriteRenderer.sprite = rightTopTile;
                }
                else if (j == 0)
                {
                    spriteRenderer.sprite = middleLeftTile;
                }
                else if (j == platformWidth - 1)
                {
                    spriteRenderer.sprite = middleRightTile;
                }
                else if (i == 0)
                {
                    spriteRenderer.sprite = middleTopTile;
                }
                else if (i == platformHeight - 1)
                {
                    spriteRenderer.sprite = middleBottomTile;
                }
                else 
                {
                    spriteRenderer.sprite = origin;
                }

                tile.transform.localPosition = new Vector3(j * origin.bounds.size.x, -i * origin.bounds.size.y, 0);
            }
        }
    }

    private void resizeCollider()
    {
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(platformWidth * origin.bounds.size.x, platformHeight * origin.bounds.size.y);
        boxCollider.offset = new Vector2((platformWidth - 1) * origin.bounds.size.x / 2f, -(platformHeight - 1) * origin.bounds.size.y / 2f);
        float topPadding = origin.bounds.size.y * 0.7f;
        boxCollider.size -= new Vector2(0, topPadding);
        boxCollider.offset -= new Vector2(0, topPadding / 2f);
    }

    [ContextMenu("Generate Platform")]
    public void generatePlatform()
    {
        tileContainer = transform.GetChild(0);

        clearPlatform();
        buildPlatform();
        resizeCollider();
    }

    private void clearPlatform()
    {
        for (int i = tileContainer.childCount - 1; i >= 0; i--)
        {
            GameObject tile = tileContainer.GetChild(i).gameObject;

            if (Application.isPlaying)
            {
                tile.SetActive(false);
                Destroy(tile);
            }
            else
            {
                DestroyImmediate(tile);
            }
        }
    }
}
