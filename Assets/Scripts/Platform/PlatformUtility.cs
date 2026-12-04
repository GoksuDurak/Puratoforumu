using UnityEngine;

public static class PlatformUtility
{
    public static Vector2 getPlatformVelocity(Collider2D objectCollider)
    {
        Vector2 origin = new Vector2(objectCollider.bounds.center.x, objectCollider.bounds.min.y + 0.05f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.15f, LayerMask.GetMask("Ground"));

        if (hit.collider != null)
        {
            MovingPlatform platform = hit.collider.GetComponentInParent<MovingPlatform>();

            if (platform != null)
            {
                return platform.platformVelocity;
            }
        }

        return Vector2.zero;
    }
}