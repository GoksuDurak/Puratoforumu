using UnityEngine;
using System.Collections;

public class BreakablePlatform : MonoBehaviour
{
    public float breakDelay = 1f;
    public float respawnDelay = 3f;

    public float shakeIntensity = 0.03f;
    public float breakAnimationDuration = 0.65f;
    public float scatterForce = 2f;
    public float gravity = 8f;

    private bool isBreaking = false;
    private BoxCollider2D boxCollider;
    private Transform tileContainer;
    public Rigidbody2D[] dropObjects;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        tileContainer = transform.GetChild(0);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && !isBreaking)
        {
            foreach (ContactPoint2D contact in other.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    StartCoroutine(breakPlatform());
                    break;
                }
            }
        }
    }

    private IEnumerator breakPlatform()
    {
        isBreaking = true;

        // Shake animation
        Vector3 originalPosition = tileContainer.localPosition;
        float elapsed = 0f;

        while (elapsed < breakDelay)
        {
            float x = Random.Range(-shakeIntensity, shakeIntensity);
            tileContainer.localPosition = originalPosition + new Vector3(x, 0, 0);
            elapsed += Time.deltaTime;

            yield return null;
        }

        tileContainer.localPosition = originalPosition;

        // Disable collision
        boxCollider.enabled = false;
        dropPlatformObjects();

        // Save tile positions
        int tileCount = tileContainer.childCount;

        Vector3[] originalPositions = new Vector3[tileCount];
        Vector3[] velocities = new Vector3[tileCount];
        float[] rotationSpeeds = new float[tileCount];

        for (int i = 0; i < tileCount; i++)
        {
            Transform tile = tileContainer.GetChild(i);
            originalPositions[i] = tile.localPosition;
            velocities[i] = new Vector3(Random.Range(-scatterForce, scatterForce), Random.Range(0f, scatterForce), 0);
            rotationSpeeds[i] = Random.Range(-180f, 180f);
        }

        // Breaking animation
        elapsed = 0f;

        while (elapsed < breakAnimationDuration)
        {
            for (int i = 0; i < tileCount; i++)
            {
                Transform tile = tileContainer.GetChild(i);
                Vector3 fall = Vector3.down * (0.5f * gravity * elapsed * elapsed);
                tile.localPosition = originalPositions[i] + velocities[i] * elapsed + fall;
                tile.localRotation = Quaternion.Euler(0, 0, rotationSpeeds[i] * elapsed);
                tile.localScale = Vector3.one * (1f - elapsed / breakAnimationDuration);
            }

            elapsed += Time.deltaTime;

            yield return null;
        }

        tileContainer.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(respawnDelay);

        // Restore every tile
        for (int i = 0; i < tileCount; i++)
        {
            Transform tile = tileContainer.GetChild(i);
            tile.localPosition = originalPositions[i];
            tile.localRotation = Quaternion.identity;
            tile.localScale = Vector3.one;
        }

        tileContainer.gameObject.SetActive(true);
        boxCollider.enabled = true;
        isBreaking = false;
    }

    private void dropPlatformObjects()
    {
        foreach (Rigidbody2D rigidbody2D in dropObjects)
        {
            if (rigidbody2D == null) continue;
            if (!rigidbody2D.transform.IsChildOf(transform)) continue;

            rigidbody2D.transform.SetParent(null, true);
            rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        }

        foreach (Chest chest in GetComponentsInChildren<Chest>(true))
        {
            Rigidbody2D rigidbody2D = chest.GetComponent<Rigidbody2D>();

            if (rigidbody2D == null) continue;

            chest.transform.SetParent(null, true);
            rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}