using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool hovering;
    private ItemScriptableObject heldItem;
    private int itemAmount;
    private Image iconImage;
    private TextMeshProUGUI amountTxt;
    
    private void Awake()
    {
        iconImage = transform.GetChild(0).GetComponent<Image>();
        amountTxt = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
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
        if (iconImage == null)
        {
            iconImage = transform.GetChild(0).GetComponent<Image>();
            amountTxt = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        }
        
        if (heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
            amountTxt.text = itemAmount.ToString();
            iconImage.color = Color.white;

            if (heldItem.itemPrefab != null)
            {
                SpriteRenderer itemRenderer = heldItem.itemPrefab.GetComponentInChildren<SpriteRenderer>();

                if (itemRenderer != null)
                {
                    iconImage.color = itemRenderer.color;
                }
            }
        }
        else
        {
            iconImage.enabled = false;
            iconImage.color = Color.white;
            amountTxt.text = "";
        }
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

    public void clearSlot()
    {
        heldItem = null;
        itemAmount = 0;
        updateSlot();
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
