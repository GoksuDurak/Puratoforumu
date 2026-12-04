using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class InventorySaveData
{
    public List<SlotData> slots = new List<SlotData>();
}

[System.Serializable]

public class SlotData
{
    public string itemId;
    public int amount;
}

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase instance;
    public List<ItemScriptableObject> allItems;
    private Dictionary<string, ItemScriptableObject> itemDictionary = new Dictionary<string, ItemScriptableObject>();

    private void Awake()
    {
        instance = this;

        foreach(var item in allItems)
        {
            itemDictionary[item.itemID] = item;
        }
    }

    public ItemScriptableObject getItem(string itemID)
    {
        return itemDictionary.ContainsKey(itemID) ? itemDictionary[itemID] : null;
    }
}
