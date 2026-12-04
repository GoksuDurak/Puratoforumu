using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class Market : MonoBehaviour
{
    public static Market marketInstance;
    public GameObject marketContainer;
    public GameObject marketSlotContainerParent;
    private List<MarketSlot> marketSlots = new List<MarketSlot>();
    public List<ItemScriptableObject> allItems = new List<ItemScriptableObject>();
    private List<ItemScriptableObject> stockList = new List<ItemScriptableObject>();
    public Color highlightColor = Color.yellow;
    private Color originalColor;
    private SpriteRenderer lookedAtRenderer = null;
    public SpriteRenderer playerSpriteRenderer;
    public GameObject itemDescriptionParent;
    public Image itemDescriptionImage;
    public TMP_InputField selectedAmountInput; // This part for selecting item amount
    private ItemScriptableObject selectedMarketItem;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescriptionText;
    public TextMeshProUGUI itemMoneyText;
    public TextMeshProUGUI purchaseText;
    public TextMeshProUGUI slotTimerText;
    private int equippedMarketbarIndex = 0; // 0-5 6 hotbar slots
    public float equppedOpacity = 0.9f;
    public float normalOpacity = 0.58f;
    private int itemMoney;
    private int itemAmount;
    public Button purchaseButton;
    public Button closeButton;
    private MarketSlot currentSlot;
    private bool isTimerStarted = false; 
    private float remainingSeconds = 6 * 60 * 60; // 6 saat
    private const float refreshDuration = 6 * 60 * 60;

    void Awake()
    {
        marketInstance = this;
        marketSlots.AddRange(marketSlotContainerParent.GetComponentsInChildren<MarketSlot>(true));
        fillMarketStocks();
        updateMarketSlotOpacity();
    }

    // Update is called once per frame
    void Update()
    {
        updateItemDescription();
        if (Keyboard.current.yKey.wasPressedThisFrame && isTimerStarted)
        {
            // Debug code
            remainingSeconds -= 6 * 60 * 60;
        }
        if (isTimerStarted)
        {
            remainingSeconds -= Time.unscaledDeltaTime;

            if (remainingSeconds <= 0)
            {
                refreshMarket();
                return;
            }

            foreach (MarketSlot slot in marketSlots)
            {
                if (!slot.hasItem())
                    slot.updateTimerText(remainingSeconds);
            }
        }
    }

    public void fillStockList(List<ItemScriptableObject> itemScriptableObjects)
    {
        while (itemScriptableObjects.Count > 0)
        {
            int randomIndex = Random.Range(0 , itemScriptableObjects.Count);
            ItemScriptableObject tempItemScriptibleObject = itemScriptableObjects[randomIndex];
            itemScriptableObjects.RemoveAt(randomIndex);
            stockList.Add(tempItemScriptibleObject);
        }
    } 

    public void fillMarketStocks()
    {
        ItemScriptableObject[] tempItemScriptableObjectArray  = new ItemScriptableObject[allItems.Count];
        allItems.CopyTo(0, tempItemScriptableObjectArray, 0, allItems.Count);
        fillStockList(new List<ItemScriptableObject>(tempItemScriptableObjectArray));
        int index = 0;

        foreach (MarketSlot slot in marketSlots)
        {
            if (index >= stockList.Count)
            {
                return;
            }

            slot.setItem(stockList[index], stockList[index].maxStackSize);
            index++;
        }
    }


    private MarketSlot getHoveredSlot()
    {
        foreach (MarketSlot slot in marketSlots)
        {
            if (slot.hovering && Mouse.current.leftButton.wasPressedThisFrame)
            {
                return slot;
            }
        }

        return null;
    }

    private void updateMarketSlotOpacity()
    {
        for (int i = 0; i < marketSlots.Count; i++)
        {
            Image icon = marketSlots[i].GetComponent<Image>();
            if (icon != null)
            {
                icon.color = (i == equippedMarketbarIndex) ? new Color(1, 1, 1, equppedOpacity) : new Color(1, 1, 1, normalOpacity);
            }
        }
    }

    private void updateItemDescription()
    {
        // we get item and this gave us if we pressed this slot
        MarketSlot hoveredSlot = getHoveredSlot();
        if (hoveredSlot != null)
        {
            ItemScriptableObject hoveredItem = hoveredSlot.getItem();
            if (hoveredItem != null)
            {
                currentSlot = hoveredSlot;
                purchaseButton.gameObject.SetActive(true);
                purchaseText.gameObject.SetActive(false);
                selectedMarketItem = hoveredItem;
                equippedMarketbarIndex = marketSlots.IndexOf(hoveredSlot); // we get index because we use this index and update opcaity
                updateMarketSlotOpacity();
                itemDescriptionParent.SetActive(true);
                itemDescriptionImage.sprite = hoveredItem.icon;
                itemNameText.text = hoveredItem.name;
                itemDescriptionText.text = hoveredItem.description;
                itemMoneyText.text = "Cost : " + hoveredItem.money.ToString();
                selectedAmountInput.text = "1";
                itemMoney = hoveredItem.money;
                itemAmount = hoveredItem.maxStackSize;
            }
        }
    }

    public void buyItem()
    {
        // Buton will be unseen and text will be seen
        purchaseButton.gameObject.SetActive(false);
        purchaseText.gameObject.SetActive(true);
        // Get object amount
        int amountToBuy = int.Parse(selectedAmountInput.text);

        if (amountToBuy > currentSlot.getAmount())
        {
            // Player cant buy
            purchaseText.color = Color.red;
            purchaseText.text = "You cant buy " + amountToBuy + " item.Stock is unsufficent";
            StartCoroutine(hidePurchaseText());
            return;
        }
        else
        {
            int itemCost = amountToBuy * itemMoney;
            if (itemCost  > Player.instance.playerCoin) 
            {
                // There is not enough money
                purchaseText.color = Color.red;
                purchaseText.text = "You cant buy item cost " + itemCost + " your money "+ Player.instance.playerCoin;
                StartCoroutine(hidePurchaseText());
                return;
            }
            else
            {
                // If inventory is not enough space
                if (!isInventoryAvailable(selectedMarketItem, amountToBuy))
                {
                    purchaseText.color = Color.red;
                    purchaseText.text = "Not enough inventory space!";
                    StartCoroutine(hidePurchaseText());
                    return;
                }
                // Player will buy item and Player money will be decreased
                purchaseText.color = Color.green;
                removeItem(selectedMarketItem, amountToBuy);
                Player.instance.spendMoney(itemCost);
                addInventoryItems(selectedMarketItem, amountToBuy);
                purchaseText.text = "Purchase is succesfull your remain money is "+ Player.instance.playerCoin;
                StartCoroutine(hidePurchaseText());
                return;
            }
        }
    }

    private void removeItem(ItemScriptableObject marketItem, int amount)
    {
        // Remove item with buying amount
        int remainAmount = currentSlot.getAmount() - amount;
        if (remainAmount == 0)
        {
            // Start timing and disable this slot
            currentSlot.clearSlot();
            startMarketTimer();
            currentSlot.setSlotTimer(true);
            currentSlot.updateTimerText(remainingSeconds);
            return;
        }
        currentSlot.setItem(marketItem, remainAmount);
    }

    public bool getTimerStarted()
    {
        return isTimerStarted;
    }

    public float getRemainingSeconds()
    {
        return remainingSeconds;
    }

    public void restoreTimer(bool started, float seconds)
    {
        isTimerStarted = started;
        remainingSeconds = Mathf.Max(0, seconds);

        if (isTimerStarted && remainingSeconds <= 0)
        {
            refreshMarket();
        }
    }
    
    private void startMarketTimer()
    {
        if (isTimerStarted) return;

        isTimerStarted = true;
        remainingSeconds = refreshDuration;
    }

    private void refreshMarket()
    {
        // Clear all market slots
        foreach (MarketSlot slot in marketSlots)
        {
            slot.clearSlot();
            slot.setSlotTimer(false);
        }

        // Clear old stock list
        stockList.Clear();

        // Fill market with new random items
        fillMarketStocks();

        // Reset timer
        isTimerStarted = false;
        remainingSeconds = refreshDuration;
    }

    private void addInventoryItems(ItemScriptableObject purchasedItem, int amount)
    {
        Inventory.instance.addItem(purchasedItem, amount);
    }

    public void closeMarket()
    {
        marketContainer.SetActive(false);
        Player.instance.setPlayerMoveLocked(false);
    }

    public List<MarketSlot> getAllSlots()
    {
        return marketSlots;
    }

    public ItemScriptableObject getItemById(string itemId)
    {
        return allItems.Find(item => item != null && item.itemID == itemId);
    }

    private bool isInventoryAvailable(ItemScriptableObject addedItem, int amount)
    { 
        int availableSpace = 0;
        List<Slot> inventorySlots = Inventory.instance.getAllSlots();

        foreach(Slot slot in inventorySlots)
        {
            if (!slot.hasItem())
            {
                // If there is no item can add directly
                availableSpace += addedItem.maxStackSize;
            }
            else if (slot.getItem() == addedItem)
            {
                // Look spcae is enough
                availableSpace += Mathf.Max(0, addedItem.maxStackSize - slot.getAmount());
            }

        }

        // If space is enough then return true
        return availableSpace >= amount;
    }

    private IEnumerator hidePurchaseText()
    {
        yield return new WaitForSeconds(2f);
        purchaseText.gameObject.SetActive(false);
        purchaseButton.gameObject.SetActive(true);
    }
}
