using UnityEngine;

public class Chest : MonoBehaviour
{
    public string chestID;
    public bool isOpen = false;
    public bool isLocked = true;
    public ItemScriptableObject requiredKey;
    public ItemScriptableObject containedKey;
    public bool isRandomKeyActive;

    public ChestSaveData getSaveData()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        return new ChestSaveData
        {
            isOpen = isOpen,
            isLocked = isLocked,
            position = transform.position,
            localPosition = transform.localPosition,
            bodyType = rb != null ? rb.bodyType : RigidbodyType2D.Static
        };
    }

    public void loadSaveData(ChestSaveData data, Transform parent)
    {
        if (data.isOpen)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        isOpen = data.isOpen;
        isLocked = data.isLocked;

        transform.SetParent(parent, false);

        if (parent != null)
        {
            transform.localPosition = data.localPosition;
        }
        else
        {
            transform.position = data.position;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.bodyType = data.bodyType;
        }
    }
}