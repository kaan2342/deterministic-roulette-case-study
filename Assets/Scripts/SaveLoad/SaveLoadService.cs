using System;
using System.IO;
using UnityEngine;

public sealed class SaveLoadService
{
    public SaveLoadService(string saveFilePath)
    {
        if (string.IsNullOrWhiteSpace(saveFilePath))
        {
            throw new ArgumentException("Save file path is required.", nameof(saveFilePath));
        }

        SaveFilePath = saveFilePath;
    }

    public string SaveFilePath { get; }

    public bool SaveExists()
    {
        return File.Exists(SaveFilePath);
    }

    public bool TrySave(RouletteSessionSaveData saveData, out string message)
    {
        if (saveData == null)
        {
            message = "No session data was provided for saving.";
            return false;
        }

        try
        {
            var directoryPath = Path.GetDirectoryName(SaveFilePath);
            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(SaveFilePath, json);
            message = $"Saved session to '{SaveFilePath}'.";
            return true;
        }
        catch (Exception exception)
        {
            message = $"Failed to save session. {exception.Message}";
            return false;
        }
    }

    public bool TryLoad(out RouletteSessionSaveData saveData, out string message)
    {
        saveData = null;

        if (!SaveExists())
        {
            message = "No saved session file was found.";
            return false;
        }

        try
        {
            var json = File.ReadAllText(SaveFilePath);
            saveData = JsonUtility.FromJson<RouletteSessionSaveData>(json);
            if (saveData == null)
            {
                message = "Saved session file could not be parsed.";
                return false;
            }

            message = $"Loaded session from '{SaveFilePath}'.";
            return true;
        }
        catch (Exception exception)
        {
            message = $"Failed to load session. {exception.Message}";
            return false;
        }
    }

    public bool TryDelete(out string message)
    {
        if (!SaveExists())
        {
            message = "No saved session file was found.";
            return false;
        }

        try
        {
            File.Delete(SaveFilePath);
            message = $"Deleted save file '{SaveFilePath}'.";
            return true;
        }
        catch (Exception exception)
        {
            message = $"Failed to delete save file. {exception.Message}";
            return false;
        }
    }
}
