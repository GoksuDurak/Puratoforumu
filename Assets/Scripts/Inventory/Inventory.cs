using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class Inventory : MonoBehaviour
{
    public static Inventory instance;
    public GameObject hotBarObject;
    public GameObject inventorySlotParent;
    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotBarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();
    public Image dragIcon;
    public float pickupRange = 3f;
    private Item lookedAtItem = null;
    public Color highlightColor = Color.yellow;
    private Color originalColor;
    private SpriteRenderer lookedAtRenderer = null;
    public SpriteRenderer playerSpriteRenderer;
    public GameObject itemDescriptionParent;
    public GameObject handItemPrefab;
    private GameObject currentHandItem; // Sahnede oluşan obje
    public Image itemDescriptionImage;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescriptionText;

    private int equippedHotbarIndex = 0; // 0-5 6 hotbar slots
    public float equppedOpacity = 0.9f;
    public float normalOpacity = 0.58f;

    private Slot draggedSlot = null;
    private bool isDragging = false;

    private void Awake()
    {
        instance = this;
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
        hotBarSlots.AddRange(hotBarObject.GetComponentsInChildren<Slot>());

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotBarSlots);
    }

    void Update()
    {
        detectLookedAtItem();
        pickUp();
        startDrag();
        updateDragItemPosition();
        EndDrag();
        handleHotBarSelection();
        handleDropEquippedItem();
        updateHotbarOpacity();
        updateItemDescription();
    }

    public void addItem(ItemScriptableObject itemToAdd, int amount)
    {
        int remaining = amount;
        foreach (Slot slot in allSlots)
        {
            if (slot.hasItem() && slot.getItem() == itemToAdd)
            {
                // If item is same and slot has item
                int currentAmount = slot.getAmount();
                int maxStack = itemToAdd.maxStackSize;
                if (currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.setItem(itemToAdd, currentAmount + amountToAdd);
                    remaining -= amountToAdd;

                    if (remaining <= 0) return;
                }
            }
        }

        foreach (Slot slot in allSlots)
        {
            if (!slot.hasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.setItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;

                if (remaining <= 0) return;
            }
        }

        if (remaining > 0)
        {
            Debug.Log("Inventory is full, could not add " + remaining + " of " + itemToAdd.itemName);
        }
    }

    private void startDrag()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Slot hoveredSlot = getHoveredSlot();
            if (hoveredSlot != null && hoveredSlot.hasItem())
            {
                draggedSlot = hoveredSlot;
                isDragging = true;

                // Show Drag icon
                dragIcon.sprite = hoveredSlot.getItem().icon;
                Color itemColor = Color.white;
                if (hoveredSlot.getItem().itemPrefab != null)
                {
                    SpriteRenderer itemRenderer = hoveredSlot.getItem().itemPrefab.GetComponentInChildren<SpriteRenderer>();

                    if (itemRenderer != null)
                    {
                        itemColor = itemRenderer.color;
                    }
                }

                itemColor.a = 0.5f;
                dragIcon.color = itemColor;
                dragIcon.enabled = true;
            }
        }
    }

    private void EndDrag()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            Slot hovered = getHoveredSlot();
            if (hovered != null)
            {
                handleDrop(draggedSlot, hovered);
                dragIcon.enabled = false;
                draggedSlot = null;
                isDragging = false;
            }
        }
    }

    private void handleDrop(Slot from, Slot to)
    {
        // Fromdan to slotuna koy
        if (from == to) return;

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            if (!from.hasItem()) return;

            if (!to.hasItem())
            {
                to.setItem(from.getItem(), 1);
            }
            else if (to.getItem() == from.getItem() && to.getAmount() < to.getItem().maxStackSize)
            {
                to.setItem(to.getItem(), to.getAmount() + 1);
            }
            else
            {
                return;
            }

            int remaining = from.getAmount() - 1;

            if (remaining <= 0)
            {
                from.clearSlot();
            }
            else
            {
                from.setItem(from.getItem(), remaining);
            }

            return;
        }

        // Stacking
        if (to.hasItem() && to.getItem() == from.getItem())
        {
            int max = to.getItem().maxStackSize;
            int space = max - to.getAmount();

            if (space > 0)
            {
                int move = Mathf.Min(space, from.getAmount());
                to.setItem(to.getItem(), to.getAmount() + move);
                from.setItem(from.getItem(), from.getAmount() - move);

                if (from.getAmount() <= 0)
                {
                    from.clearSlot();
                }

                return;
            }
        }

        // Different Item
        if (to.hasItem())
        {
            ItemScriptableObject tempItem = to.getItem();
            int tempAmonut = to.getAmount();

            to.setItem(from.getItem(), from.getAmount());
            from.setItem(tempItem, tempAmonut);

            return;
        }

        // Empty Slot
        to.setItem(from.getItem(), from.getAmount());
        from.clearSlot();
    }

    private void updateDragItemPosition()
    {
        if (isDragging)
        {
            // get mouse position
            dragIcon.transform.position = Mouse.current.position.ReadValue();
        }
    }

    private Slot getHoveredSlot()
    {
        foreach (Slot slot in allSlots)
        {
            if (slot.hovering)
            {
                return slot;
            }
        }

        return null;
    }
    
    private void pickUp()
    {
        if (lookedAtRenderer != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            Item item = lookedAtRenderer.GetComponent<Item>();
            if (item != null)
            {
                // Get item and destroy item
                addItem(item.item, item.amount);
                Destroy(item.gameObject);
            }
        }
    }


    private void detectLookedAtItem()
    {
        if (lookedAtRenderer != null)
        {
            lookedAtRenderer.color = originalColor;
            lookedAtRenderer = null;
            originalColor = default;
        }

        Vector2 direction = playerSpriteRenderer.flipX ? Vector2.left : Vector2.right;
        Collider2D playerCollider = playerSpriteRenderer.GetComponent<Collider2D>();

        Vector2 origin = (Vector2)playerCollider.bounds.center + direction * (playerCollider.bounds.extents.x + 0.1f);

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            origin,
            new Vector2(0.1f, playerCollider.bounds.size.y - 0.1f),
            0f,
            direction,
            pickupRange
        );

        Item closestItem = null;
        float closestDistance = Mathf.Infinity;

        foreach (RaycastHit2D hit in hits)
        {
            Item item = hit.collider.GetComponent<Item>();

            if (item != null && hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestItem = item;
            }
        }

        if (closestItem != null)
        {
            SpriteRenderer spriteRenderer = closestItem.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
                spriteRenderer.color = Color.Lerp(originalColor, Color.white, 0.4f);
                lookedAtRenderer = spriteRenderer;
            }
        }
    }

    private void updateHotbarOpacity()
    {
        for (int i = 0; i < hotBarSlots.Count; i++)
        {
            Image icon = hotBarSlots[i].GetComponent<Image>();
            if (icon != null)
            {
                icon.color = (i == equippedHotbarIndex) ? new Color(1, 1, 1, equppedOpacity) : new Color(1, 1, 1, normalOpacity);
            }
        }
    }

    private void handleHotBarSelection()
    {
        for (int i = 0; i < 6; i++)
        {
            if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
            {
                equippedHotbarIndex = i;
                updateHotbarOpacity();
                if (currentHandItem != null)
                {
                    Destroy(currentHandItem);
                    currentHandItem = null;
                }
                if (hotBarSlots[equippedHotbarIndex].hasItem()) 
                {
                    GameObject prefab = hotBarSlots[equippedHotbarIndex].getItem().handItemPrefab;
                    if (prefab != null)
                    {
                        currentHandItem = Instantiate(prefab, transform.position, transform.rotation);
                    }
                }
            }
        }
    }

    private void handleDropEquippedItem()
    {
        if (!Keyboard.current.qKey.wasPressedThisFrame) return;
        Slot equippedSlot = hotBarSlots[equippedHotbarIndex];
        if (!equippedSlot.hasItem()) return;
        ItemScriptableObject itemScriptableObject = equippedSlot.getItem();
        GameObject prefab = itemScriptableObject.itemPrefab;
        if (prefab == null) return;
        GameObject dropped = Instantiate(prefab, playerSpriteRenderer.transform.position + (playerSpriteRenderer.flipX ? Vector3.left : Vector3.right) * 1.5f, Quaternion.identity, SaveWorldSystem.instance.droppedItemsParent);
        Item item = dropped.GetComponent<Item>();
        item.item = itemScriptableObject;
        int dropAmount = Keyboard.current.leftCtrlKey.isPressed ? equippedSlot.getAmount() : 1;
        item.amount = dropAmount;
        consumeEquippedItem(dropAmount);
    }

    private void updateItemDescription()
    {
        Slot hoveredSlot = getHoveredSlot();
        if (hoveredSlot != null)
        {
            ItemScriptableObject hoveredItem = hoveredSlot.getItem();
            if (hoveredItem != null)
            {
                itemDescriptionParent.SetActive(true);
                itemDescriptionImage.sprite = hoveredItem.icon;
                itemDescriptionImage.color = Color.white;
                if (hoveredItem.itemPrefab != null)
                {
                    SpriteRenderer itemRenderer = hoveredItem.itemPrefab.GetComponentInChildren<SpriteRenderer>();

                    if (itemRenderer != null)
                    {
                        itemDescriptionImage.color = itemRenderer.color;
                    }
                }
                itemNameText.text = hoveredItem.itemName;
                itemDescriptionText.text = hoveredItem.description;
                return;
            }
        }
        itemDescriptionParent.SetActive(false);
    }

    public void consumeEquippedItem(int amount = 1)
    {
        Slot equippedSlot = hotBarSlots[equippedHotbarIndex];
        if (!equippedSlot.hasItem()) return;
        int newAmount = equippedSlot.getAmount() - amount;
        if (newAmount <= 0)
        {
            equippedSlot.clearSlot();
        }
        else
        {
            equippedSlot.setItem(equippedSlot.getItem(), newAmount);
        }
    }

    public List<Slot> getAllSlots()
    {
        return allSlots;
    }

    public ItemScriptableObject getEquippedItem()
    {
        return hotBarSlots[equippedHotbarIndex].getItem();
    }
}
