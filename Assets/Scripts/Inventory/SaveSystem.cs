using UnityEngine;
using System.IO;
using UnityEngine.InputSystem;
using System;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem instance;
    private string path;

    private void Awake()
    {
        instance = this;
        path = SavePath.getPath("inventory.json");
    }

    public void saveInventory()
    {
        InventorySaveData inventorySaveData = new InventorySaveData();

        foreach (Slot slot in Inventory.instance.getAllSlots())
        {
            SlotData slotData = new SlotData();

            if (slot.hasItem())
            {
                slotData.itemId = slot.getItem().itemID;
                slotData.amount = slot.getAmount();
            }
            else
            {
                slotData.itemId = "";
                slotData.amount = 0;
            }

            inventorySaveData.slots.Add(slotData);
        }

        string json = JsonUtility.ToJson(inventorySaveData, true);
        File.WriteAllText(path, json);

        Debug.Log("Saved To : "+ path);
    }

    public void loadInventory()
    {
        if (!File.Exists(path))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(path);
        InventorySaveData inventorySaveData = JsonUtility.FromJson<InventorySaveData>(json);
        var slots = Inventory.instance.getAllSlots();
        
        for (int i = 0; i < slots.Count; i++)
        {
            if (i >= inventorySaveData.slots.Count) break;

            SlotData slotData = inventorySaveData.slots[i];

            if (!string.IsNullOrEmpty(slotData.itemId))
            {
                ItemScriptableObject itemScriptableObject = ItemDatabase.instance.getItem(slotData.itemId);
                slots[i].setItem(itemScriptableObject, slotData.amount);
            }
            else
            {
                slots[i].clearSlot();
            }
        }

        Debug.Log("Inventory Loaded");
    }
}
