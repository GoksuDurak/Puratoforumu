using UnityEngine;
using System.IO;

public static class SavePath
{
    public static string getPath(string fileName)
    {
        string gameFolder = Directory.GetParent(Application.dataPath).FullName;
        string saveFolder = Path.Combine(gameFolder, "Saves");

        Directory.CreateDirectory(saveFolder);

        return Path.Combine(saveFolder, fileName);
    }
}