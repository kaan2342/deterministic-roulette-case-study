using System.IO;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public abstract class GenericConfig<T> : ScriptableObject where T : GenericConfig<T>
{
    private const string LegacyConfigLocation = "Configs";
    private const string ConfigSaveDirectory = "Assets/Data/Resources";

    private static T s_instance;

    public static T Instance
    {
        get
        {
            if (s_instance == null)
            {
                Load();
                if (s_instance == null)
                {
                    CreateConfig();
                }
            }

            return s_instance;
        }
        set => s_instance = value;
    }

    private static void Load()
    {
        var typeName = typeof(T).Name;
        s_instance = Resources.Load<T>(typeName);
        if (s_instance == null)
        {
            s_instance = Resources.Load<T>($"{LegacyConfigLocation}/{typeName}");
        }
    }

    private static void CreateConfig()
    {
#if UNITY_EDITOR
        var typeName = typeof(T).Name;
        var asset = CreateInstance<T>();
        ValidateDirectory(ConfigSaveDirectory);
        var savePath = $"{ConfigSaveDirectory}/{typeName}.asset";

        AssetDatabase.CreateAsset(asset, savePath);
        AssetDatabase.SaveAssets();

        s_instance = asset;
        Debug.LogWarning($"Failed to find {typeName} - created a new one");
#endif
    }

    private static void ValidateDirectory(string directory)
    {
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
