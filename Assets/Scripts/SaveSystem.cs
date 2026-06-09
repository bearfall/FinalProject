using System.Collections.Generic;
using UnityEngine;
using System.IO;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 存檔系統
/// 管理植物蒐藏的存檔和讀檔
/// </summary>
public class SaveSystem : MonoBehaviour
{
    private static SaveSystem instance;
    private string savePath;
    private string collectionFileName = "plant_collection.json";

    [System.Serializable]
    private class CollectionData
    {
        public List<PlantData> plants = new List<PlantData>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeSavePath();
    }

    public static SaveSystem Instance => instance;

    /// <summary>
    /// 初始化存檔路徑
    /// </summary>
    private void InitializeSavePath()
    {
        #if UNITY_EDITOR
        savePath = Path.Combine(Application.persistentDataPath, "PlantLibrary");
        #else
        savePath = Path.Combine(Application.persistentDataPath, "PlantLibrary");
        #endif

        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }

        Debug.Log($"存檔路徑: {savePath}");
    }

    /// <summary>
    /// 保存蒐藏
    /// </summary>
    public void SaveCollection(List<Plant> plants)
    {
        try
        {
            CollectionData data = new CollectionData();
            
            foreach (var plant in plants)
            {
                if (plant != null)
                {
                    data.plants.Add(new PlantData(plant));
                }
            }

            string json = JsonUtility.ToJson(new CollectionDataWrapper { collection = data }, true);
            string filePath = Path.Combine(savePath, collectionFileName);
            
            File.WriteAllText(filePath, json);
            Debug.Log($"蒐藏已保存到: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"保存蒐藏時發生錯誤: {e.Message}");
        }
    }

    /// <summary>
    /// 加載蒐藏
    /// </summary>
    public List<Plant> LoadCollection()
    {
        try
        {
            string filePath = Path.Combine(savePath, collectionFileName);
            
            if (!File.Exists(filePath))
            {
                Debug.Log("未找到存檔檔案，返回空列表");
                return new List<Plant>();
            }

            string json = File.ReadAllText(filePath);
            CollectionDataWrapper wrapper = JsonUtility.FromJson<CollectionDataWrapper>(json);
            
            if (wrapper?.collection?.plants == null)
            {
                return new List<Plant>();
            }

            List<Plant> plants = new List<Plant>();
            foreach (var plantData in wrapper.collection.plants)
            {
                Plant plant = ScriptableObject.CreateInstance<Plant>();
                plant.SetData(
                    plantData.plantName,
                    plantData.category,
                    plantData.description,
                    null,
                    plantData.scientificName,
                    plantData.habitat
                );
                plants.Add(plant);
            }

            Debug.Log($"已加載 {plants.Count} 個蒐藏的植物");
            return plants;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"加載蒐藏時發生錯誤: {e.Message}");
            return new List<Plant>();
        }
    }

    /// <summary>
    /// 刪除存檔
    /// </summary>
    public void DeleteSaveData()
    {
        try
        {
            string filePath = Path.Combine(savePath, collectionFileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log("存檔已刪除");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"刪除存檔時發生錯誤: {e.Message}");
        }
    }

    /// <summary>
    /// 檢查是否存在存檔
    /// </summary>
    public bool HasSaveData()
    {
        string filePath = Path.Combine(savePath, collectionFileName);
        return File.Exists(filePath);
    }

    /// <summary>
    /// 獲取存檔路徑
    /// </summary>
    public string GetSavePath()
    {
        return savePath;
    }

    // 用於JsonUtility序列化的包裝類
    [System.Serializable]
    private class CollectionDataWrapper
    {
        public CollectionData collection;
    }
}
