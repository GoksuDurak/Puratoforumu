using UnityEngine;
using System.IO;
using UnityEngine.InputSystem;
using System;

public class SaveMarketSystem : MonoBehaviour
{
    public static SaveMarketSystem instance;
    private string path;

    private void Awake()
    {
        instance = this;
        path = SavePath.getPath("market.json");
    }

    public void saveMarket()
    {
        MarketSaveData marketSaveData = new MarketSaveData();

        foreach (MarketSlot marketSlots in Market.marketInstance.getAllSlots())
        {
            MarketSlotData marketSlotData = new MarketSlotData();

            if (marketSlots.hasItem())
            {
                marketSlotData.itemId = marketSlots.getItem().itemID;
                marketSlotData.amount = marketSlots.getAmount();
            }
            else
            {
                marketSlotData.itemId = "";
                marketSlotData.amount = 0;
            }

            marketSlotData.isOutOfStock = marketSlots.getSlotTimer();
            marketSaveData.marketSlots.Add(marketSlotData);
        }

        marketSaveData.timerStarted = Market.marketInstance.getTimerStarted();
        marketSaveData.remainingSeconds = Market.marketInstance.getRemainingSeconds();
        marketSaveData.savedAtUtc = DateTime.UtcNow.ToString("O");
        string json = JsonUtility.ToJson(marketSaveData, true);
        File.WriteAllText(path, json);

        Debug.Log("Saved To : "+ path);
    }

    public void loadMarket()
    {
        if (!File.Exists(path))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(path);
        MarketSaveData marketSaveData = JsonUtility.FromJson<MarketSaveData>(json);
        var marketSlots = Market.marketInstance.getAllSlots();
        
        for (int i = 0; i < marketSlots.Count; i++)
        {
            if (i >= marketSaveData.marketSlots.Count) break;

            MarketSlotData marketSlotData = marketSaveData.marketSlots[i];

            if (!string.IsNullOrEmpty(marketSlotData.itemId))
            {
                ItemScriptableObject itemScriptableObject = Market.marketInstance.getItemById(marketSlotData.itemId);
                marketSlots[i].setItem(itemScriptableObject, marketSlotData.amount);
            }
            else
            {
                marketSlots[i].clearSlot();
                marketSlots[i].setSlotTimer(marketSlotData.isOutOfStock);
            }
        }

        float remaining = marketSaveData.remainingSeconds;

        if (marketSaveData.timerStarted && DateTime.TryParse(marketSaveData.savedAtUtc, out DateTime savedTime))
        {
            double elapsed = (DateTime.UtcNow - savedTime.ToUniversalTime()).TotalSeconds;
            remaining -= (float)Math.Max(0, elapsed);
        }

        Market.marketInstance.restoreTimer(marketSaveData.timerStarted, remaining);

        Debug.Log("Market Loaded");
    }
}
