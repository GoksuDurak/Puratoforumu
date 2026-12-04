using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
public class MarketSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool hovering;
    private ItemScriptableObject heldItem;
    private int itemAmount;
    private Image iconImage;
    private TextMeshProUGUI amountTxt;
    private TextMeshProUGUI slotTimerText;

    private void Awake()
    {
        initializeComponents();
    }

    public ItemScriptableObject getItem()
    {
        return heldItem;
    }

    public int getAmount()
    {
        return itemAmount;
    }

    public void setItem(ItemScriptableObject item, int amount = 1)
    {
        heldItem = item;
        itemAmount = amount;

        updateSlot();
    }

    public void updateSlot()
    {
        initializeComponents();
        
        if (heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
            amountTxt.text = itemAmount.ToString();
        }
        else
        {
            iconImage.enabled = false;
            amountTxt.text = "";
        }
    }

    public void setSlotTimer(bool isActive)
    {
        initializeComponents();
        slotTimerText.gameObject.SetActive(isActive);
    }

    public bool getSlotTimer()
    {
        initializeComponents();
        return slotTimerText.gameObject.activeSelf;
    }

    public int addAmount(int amountToAdd)
    {
        itemAmount += amountToAdd;
        updateSlot();
        return itemAmount;
    }

    public int removeAmount(int amountToRemove)
    {
        itemAmount -= amountToRemove;
        if(itemAmount <= 0)
        {
            clearSlot();
        }
        else
        {
            updateSlot();
        }
        return itemAmount;
    }

    private void initializeComponents()
    {
        if (iconImage == null)
            iconImage = transform.GetChild(0).GetComponent<Image>();

        if (amountTxt == null)
            amountTxt = transform.GetChild(1).GetComponent<TextMeshProUGUI>();

        if (slotTimerText == null)
            slotTimerText = transform.GetChild(2).GetComponent<TextMeshProUGUI>();
    }

    public void clearSlot()
    {
        heldItem = null;
        itemAmount = 0;
        updateSlot();
    }

    public void updateTimerText(float seconds)
    {
        initializeComponents();

        TimeSpan time = TimeSpan.FromSeconds(Mathf.Max(0, seconds));
        slotTimerText.text = $"Out of Stock!\nRestock in: {time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";
    }
    
    public bool hasItem()
    {
        return heldItem != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }
}
