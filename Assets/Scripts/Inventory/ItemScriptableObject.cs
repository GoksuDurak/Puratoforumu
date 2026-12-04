using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "NewItem")]
public class ItemScriptableObject : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string itemID;
    public string itemName;
    public Sprite icon;
    public int maxStackSize;
    public GameObject itemPrefab;
    public GameObject handItemPrefab;
    public string description;
    public int money;
}
