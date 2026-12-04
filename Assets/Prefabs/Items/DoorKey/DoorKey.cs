using UnityEngine;
using UnityEngine.InputSystem;

public class DoorKey : MonoBehaviour
{
    // Update is called once per frame

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Door nearbyDoor = Player.instance.getNearbyDoor();
            ItemScriptableObject doorKey = Inventory.instance.getEquippedItem();
            if (doorKey != null)
            {
                if (nearbyDoor != null && nearbyDoor.isLocked && nearbyDoor.doorID == doorKey.itemID)
                {
                    Player.instance.openDoor(nearbyDoor);
                    Inventory.instance.consumeEquippedItem(1);
                    Destroy(gameObject);
                }
            }
        }
    }
}
