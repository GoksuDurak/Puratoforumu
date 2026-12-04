using UnityEngine;

[System.Serializable]
public class LootData
{
    public GameObject lootPrefab;

    [Range(0f, 100f)]
    public float dropChance = 100f;

    public int minAmount = 1;
    public int maxAmount = 1;
}