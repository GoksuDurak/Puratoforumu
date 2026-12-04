using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class MarketSaveData
{
    public List<MarketSlotData> marketSlots = new List<MarketSlotData>();
    public bool timerStarted;
    public float remainingSeconds;
    public string savedAtUtc;
}

[System.Serializable]

public class MarketSlotData
{
    public string itemId;
    public int amount;
    public bool isOutOfStock;
}

public class MarketItemDatabase : MonoBehaviour
{
    public static MarketItemDatabase instance;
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
