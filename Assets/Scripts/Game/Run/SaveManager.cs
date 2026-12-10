using System;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    private const string FileName = "run_save.json";

    private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static bool ContinueRequested { get; set; }

    public static bool HasValidSave() => TryLoad(out _);

    public static void Save(SaveData data)
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"No se pudo guardar la partida: {e.Message}");
        }
    }

    public static bool TryLoad(out SaveData data)
    {
        data = null;
        if (!File.Exists(FilePath))
            return false;

        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning($"El guardado está dañado: {e.Message}");
            data = null;
        }

        return data != null && data.deck != null && data.deck.Count > 0 && data.gauchos != null;
    }

    public static void Delete()
    {
        try
        {
            if (File.Exists(FilePath))
                File.Delete(FilePath);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"No se pudo borrar el guardado: {e.Message}");
        }
    }
}
