using UnityEngine;
using UnityEngine.InputSystem;

public class Stamina : MonoBehaviour
{
    public int staminaIncrease = 10;
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Inventory.instance.consumeEquippedItem(1);
            Player.instance.addStamina(staminaIncrease);
            Destroy(gameObject);
        }
    }
}
