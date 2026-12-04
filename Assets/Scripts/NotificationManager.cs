using TMPro;
using UnityEngine;
using System.Collections;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager instance;
    public TextMeshProUGUI descriptionText;
    public GameObject notificationContainer;
    private Coroutine notificationCoroutine;

    void Awake()
    {
        instance = this;
        notificationContainer.SetActive(false);
    }

    public void showNotification(string message)
    {
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        descriptionText.text = message;
        notificationContainer.SetActive(true);
        notificationCoroutine = StartCoroutine(hideNotification());
    }

    private IEnumerator hideNotification()
    {
        yield return new WaitForSecondsRealtime(3f);
        notificationContainer.SetActive(false);
        notificationCoroutine = null;
    }

    public void showLockedNotification(ItemScriptableObject requiredKey, string message)
    {
        ItemScriptableObject equippedItem = Inventory.instance.getEquippedItem();

        if (requiredKey != null && equippedItem != null && equippedItem.itemID == requiredKey.itemID)
        {
            showNotification("<color=#55FF55>Unlocked successfully!</color>");
            return;
        }

        showNotification(message);
    }
}
