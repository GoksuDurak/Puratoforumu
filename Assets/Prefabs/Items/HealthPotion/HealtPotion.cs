using UnityEngine;
using UnityEngine.InputSystem;

public class HealtPotion : MonoBehaviour
{
    public int healthIncrease = 10;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Inventory.instance.consumeEquippedItem(1);
            Player.instance.addHealth(healthIncrease);
            Destroy(gameObject);
        }
    }
}
