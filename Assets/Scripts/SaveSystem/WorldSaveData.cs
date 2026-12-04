using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class WorldSaveData
{
    public List<int> collectedCoins = new List<int>();
    public List<MovingPlatformSaveData> movingPlatforms = new List<MovingPlatformSaveData>();
    public List<EnemySaveData> enemies = new List<EnemySaveData>();
    public List<DoorSaveData> doors = new List<DoorSaveData>();
    public List<DroppedItemSaveData> droppedItems = new List<DroppedItemSaveData>();
    public List<ChestSaveData> chests = new List<ChestSaveData>();
}

[Serializable]
public class MovingPlatformSaveData
{
    public Vector2 position;
    public bool movingToTarget;
}

[Serializable]
public class EnemySaveData
{
    public Vector3 position;
    public int health;
    public int direction;
    public bool isDead;
    public bool flipX;
    public bool detachedFromParent;
    public RigidbodyType2D bodyType;
    public string enemyID;
}

[Serializable]
public class DoorSaveData
{
    public string doorID;
    public bool isOpen;
    public bool isLocked;
}

[Serializable]
public class DroppedItemSaveData
{
    public string itemID;
    public int amount;
    public Vector3 position;
    public bool isCoin;
    public RigidbodyType2D bodyType;
    public float gravityScale;
}

[Serializable]
public class ChestSaveData
{
    public string chestID;
    public bool isOpen;
    public bool isLocked;
    public Vector3 position;
    public string parentID;
    public RigidbodyType2D bodyType;
    public Vector3 localPosition;
}