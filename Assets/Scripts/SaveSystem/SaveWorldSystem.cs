using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class SaveWorldSystem : MonoBehaviour
{
    public static SaveWorldSystem instance;
    public GameObject platformsParent;
    private MovingPlatform[] movingPlatforms;
    public GameObject coinsParent;
    private List<GameObject> coins = new List<GameObject>();
    private Dictionary<string, Enemy> enemyMap = new Dictionary<string, Enemy>();
    private Enemy[] enemies;
    private Door[] doors;
    private Chest[] chests;
    private Dictionary<string, Chest> chestMap = new Dictionary<string, Chest>();
    private Dictionary<string, Transform> chestParentMap = new Dictionary<string, Transform>();
    private Dictionary<Transform, string> chestParentIDs = new Dictionary<Transform, string>();
    private string savePath;
    public Transform droppedItemsParent;
    public List<ItemScriptableObject> worldItems = new List<ItemScriptableObject>();
    public GameObject coinPrefab;
    private void Awake()
    {
        instance = this;
        savePath = SavePath.getPath("world.json");
        enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Include);
        doors = FindObjectsByType<Door>(FindObjectsInactive.Include);
        chests = FindObjectsByType<Chest>(FindObjectsInactive.Include);

        foreach (Chest chest in chests)
        {
            chestMap.Add(getEnemyID(chest.transform), chest);

            Transform parent = chest.transform.parent;

            if (parent != null && !chestParentIDs.ContainsKey(parent))
            {
                string parentID = getEnemyID(parent);

                chestParentMap.Add(parentID, parent);
                chestParentIDs.Add(parent, parentID);
            }
        }

        foreach (Enemy enemy in enemies)
        {
            enemyMap.Add(getEnemyID(enemy.transform), enemy);
        }

        movingPlatforms = platformsParent.GetComponentsInChildren<MovingPlatform>(true);

        foreach (Transform coin in coinsParent.GetComponentsInChildren<Transform>(true))
        {
            if (coin.CompareTag("Coin"))
            {
                coins.Add(coin.gameObject);
            }
        }
    }

    public void saveWorld()
    {
        Debug.Log("World Save Started");
        WorldSaveData data = new WorldSaveData();

        for (int i = 0; i < coins.Count; i++)
        {
            if (coins[i] == null)
            {
                data.collectedCoins.Add(i);
            }
        }

        foreach (MovingPlatform platform in movingPlatforms)
        {
            data.movingPlatforms.Add(platform.getSaveData());
        }

        foreach (var pair in enemyMap)
        {
            EnemySaveData enemyData;

            if (pair.Value == null)
            {
                enemyData = new EnemySaveData();
                enemyData.isDead = true;
            }
            else
            {
                enemyData = pair.Value.getSaveData();
            }

            enemyData.enemyID = pair.Key;
            data.enemies.Add(enemyData);
        }

        foreach (Door door in doors)
        {
            data.doors.Add(door.getSaveData());
        }

        foreach (var pair in chestMap)
        {
            ChestSaveData chestData;

            if (pair.Value == null)
            {
                chestData = new ChestSaveData();
                chestData.isOpen = true;
            }
            else
            {
                chestData = pair.Value.getSaveData();

                Transform parent = pair.Value.transform.parent;

                if (parent != null && chestParentIDs.TryGetValue(parent, out string parentID))
                {
                    chestData.parentID = parentID;
                }
            }

            chestData.chestID = pair.Key;
            data.chests.Add(chestData);
        }

        Debug.Log("Dropped Items Save Started");

        saveDroppedItems(data);

        Debug.Log("Dropped Items Save Finished");

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("World Saved");
    }

    public void loadWorld()
    {
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        WorldSaveData data = JsonUtility.FromJson<WorldSaveData>(json);

        if (data.movingPlatforms != null)
        {
            for (int i = 0; i < movingPlatforms.Length && i < data.movingPlatforms.Count; i++)
            {
                movingPlatforms[i].loadSaveData(data.movingPlatforms[i]);
            }
        }

        if (data.enemies != null)
        {
            foreach (EnemySaveData enemyData in data.enemies)
            {
                if (string.IsNullOrEmpty(enemyData.enemyID)) continue;

                if (enemyMap.TryGetValue(enemyData.enemyID, out Enemy enemy))
                {
                    if (enemy != null)
                    {
                        enemy.loadSaveData(enemyData);
                    }
                }
            }
        }

        if (data.doors != null)
        {
            foreach (DoorSaveData doorData in data.doors)
            {
                foreach (Door door in doors)
                {
                    if (door.doorID == doorData.doorID)
                    {
                        door.loadSaveData(doorData);
                        break;
                    }
                }
            }
        }

        if (data.chests != null)
        {
            foreach (ChestSaveData chestData in data.chests)
            {
                if (string.IsNullOrEmpty(chestData.chestID)) continue;

                if (chestMap.TryGetValue(chestData.chestID, out Chest chest))
                {
                    if (chest == null) continue;

                    Transform parent = null;

                    if (!string.IsNullOrEmpty(chestData.parentID))
                    {
                        chestParentMap.TryGetValue(chestData.parentID, out parent);
                    }

                    chest.loadSaveData(chestData, parent);
                }
            }
        }

        loadDroppedItems(data);

        foreach (int index in data.collectedCoins)
        {
            if (index >= 0 && index < coins.Count && coins[index] != null)
            {
                coins[index].SetActive(false);
                Destroy(coins[index]);
            }
        }

        Debug.Log("World Loaded");
    }

   private string getEnemyID(Transform enemy)
    {
        string id = "";

        while (enemy.parent != null)
        {
            id = "/" + enemy.GetSiblingIndex() + id;
            enemy = enemy.parent;
        }

        return enemy.gameObject.scene.name + "/" + enemy.name + id;
    }

    private void saveDroppedItems(WorldSaveData data)
    {
        foreach (Transform child in droppedItemsParent)
        {
            Item item = child.GetComponent<Item>();
            Rigidbody2D rb = child.GetComponent<Rigidbody2D>();
            bool isCoin = child.CompareTag("Coin");

            if (!isCoin && (item == null || item.item == null)) continue;

            DroppedItemSaveData itemData = new DroppedItemSaveData();

            itemData.position = child.position;
            itemData.isCoin = isCoin;

            if (!isCoin)
            {
                itemData.itemID = item.item.itemID;
                itemData.amount = item.amount;
            }
            else
            {
                itemData.amount = 1;
            }

            if (rb != null)
            {
                itemData.bodyType = rb.bodyType;
                itemData.gravityScale = rb.gravityScale;
            }

            data.droppedItems.Add(itemData);
        }
    }

    private void loadDroppedItems(WorldSaveData data)
    {
        if (data.droppedItems == null) return;

        foreach (Transform child in droppedItemsParent)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (DroppedItemSaveData itemData in data.droppedItems)
        {
            GameObject prefab;
            ItemScriptableObject itemScriptableObject = null;

            if (itemData.isCoin)
            {
                prefab = coinPrefab;
            }
            else
            {
                itemScriptableObject = worldItems.Find(item => item != null && item.itemID == itemData.itemID);

                if (itemScriptableObject == null)
                {
                    Debug.LogWarning("Item not found: " + itemData.itemID);
                    continue;
                }

                prefab = itemScriptableObject.itemPrefab;
            }

            if (prefab == null) continue;

            GameObject spawnedItem = Instantiate(prefab, itemData.position, Quaternion.identity, droppedItemsParent);

            Item itemComponent = spawnedItem.GetComponent<Item>();

            if (itemComponent != null && itemScriptableObject != null)
            {
                itemComponent.item = itemScriptableObject;
                itemComponent.amount = itemData.amount;
            }

            Rigidbody2D rigidbody2D = spawnedItem.GetComponent<Rigidbody2D>();

            if (rigidbody2D != null)
            {
                rigidbody2D.bodyType = itemData.bodyType;
                rigidbody2D.gravityScale = itemData.gravityScale;
            }
        }
    }

    public void shuffleChests()
    {
        List<Chest> shuffledChests = new List<Chest>();
        List<ChestSaveData> chestPositions = new List<ChestSaveData>();
        List<Transform> chestParents = new List<Transform>();

        foreach (var pair in chestMap)
        {
            if (pair.Value == null) continue;

            shuffledChests.Add(pair.Value);
            chestPositions.Add(pair.Value.getSaveData());
            chestParents.Add(pair.Value.transform.parent);
        }

        // Shuffle chests
        for (int i = shuffledChests.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            Chest tempChest = shuffledChests[i];
            shuffledChests[i] = shuffledChests[randomIndex];
            shuffledChests[randomIndex] = tempChest;
        }

        // Apply new positions
        for (int i = 0; i < shuffledChests.Count; i++)
        {
            Chest chest = shuffledChests[i];

            chest.transform.SetParent(chestParents[i], false);
            chest.transform.localPosition = chestPositions[i].localPosition;

            Rigidbody2D rb = chest.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.bodyType = chestPositions[i].bodyType;
                rb.position = chest.transform.position;
            }
        }

        Physics2D.SyncTransforms();
        Debug.Log("Chests Shuffled");
    }
}