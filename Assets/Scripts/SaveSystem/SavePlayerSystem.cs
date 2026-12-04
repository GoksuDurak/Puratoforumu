using UnityEngine;
using System.IO;

public class SavePlayerSystem : MonoBehaviour
{
    public static SavePlayerSystem instance;
    private string savePath;

    private void Awake()
    {
        instance = this;
        savePath = SavePath.getPath("player.json");
    }

    public void savePlayer()
    {
        PlayerSaveData data = Player.instance.getSaveData();

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Player Saved To: " + savePath);
    }

    public void loadPlayer()
    {
        if (!File.Exists(savePath)) return;

        string json = File.ReadAllText(savePath);
        PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

        Player.instance.loadSaveData(data);

        Debug.Log("Player Loaded");
    }
}