using UnityEngine;
using UnityEngine.InputSystem;

public class ChestKey : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Chest nearbyChest = Player.instance.getNearbyChest();
            ItemScriptableObject chestKey = Inventory.instance.getEquippedItem();
            if (chestKey != null)
            {
                if (nearbyChest != null && nearbyChest.isLocked && !nearbyChest.isOpen && nearbyChest.requiredKey != null && nearbyChest.requiredKey.itemID == chestKey.itemID)
                {
                    nearbyChest.isLocked = false;
                    ChestManager.instance.OpenChest(nearbyChest);

                    if (nearbyChest.isOpen)
                    {
                        Inventory.instance.consumeEquippedItem(1);
                        Destroy(gameObject);
                    }
                    else
                    {
                        nearbyChest.isLocked = true;
                    }
                }
            }
        }
    }
}