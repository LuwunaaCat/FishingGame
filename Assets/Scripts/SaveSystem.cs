using UnityEngine;
using System.IO;
using System.Collections.Generic;

public static class SaveSystem
{
    static string Dir => Path.Combine(Application.persistentDataPath, "characters");
    static string PathFor(string guid) => Path.Combine(Dir, guid + ".json");

    public static void Save(SaveData data)
    {
        if (!Directory.Exists(Dir))
            Directory.CreateDirectory(Dir);

        string path = PathFor(data.guid);
        string tmp = path + ".tmp";

        File.WriteAllText(tmp, JsonUtility.ToJson(data, true)); // can change to false later, but will be harder to recover saves
        // if theres already a file there, rename it to .bak and put the new save in its place
        if (File.Exists(path))
            File.Replace(tmp, path, path + ".bak");
        // otherwise, just save the .json file
        else
            File.Move(tmp, path);
    }

    public static SaveData Load(string guid)
    {
        // falls back to .bak file when .json can't be read
        foreach (string p in new[] { PathFor(guid), PathFor(guid) + ".bak" })
        {
            if (!File.Exists(p)) continue;
            try
            {
                return JsonUtility.FromJson<SaveData>(File.ReadAllText(p));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Couldn't read {p}, {e.Message}");
            }
        }
        return null;
    }

    public static List<SaveData> LoadAll()
    {
        List<SaveData> result = new();
        if (!Directory.Exists(Dir)) return result;  // if the save directory doesn't exist, return the empty list
        foreach (string file in Directory.GetFiles(Dir, "*.json"))
        {
            string guid = Path.GetFileNameWithoutExtension(file);
            SaveData data = Load(guid);
            if (data != null && !string.IsNullOrEmpty(data.guid))   // guards against a parseable but empty file
            result.Add(data);
        }
        return result;
    }

    public static void Delete(string guid)
    {
        File.Delete(PathFor(guid));
        File.Delete(PathFor(guid + ".bak"));
    }
}