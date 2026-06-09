using System.Collections.Generic;
using System;
using UnityEngine;

/// <summary>
/// 植物蒐藏管理系統
/// 管理使用者收藏的植物
/// </summary>
public class PlantCollection : MonoBehaviour
{
    [SerializeField] private List<Plant> collectedPlants = new List<Plant>();
    private HashSet<string> collectedPlantNames = new HashSet<string>();

    private static PlantCollection instance;
    public event Action CollectionChanged;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadCollection();
    }

    public static PlantCollection Instance => instance;

    /// <summary>
    /// 新增植物到蒐藏
    /// </summary>
    public bool AddPlant(Plant plant)
    {
        if (plant == null)
        {
            Debug.LogWarning("嘗試添加空的植物引用");
            return false;
        }

        if (collectedPlantNames.Contains(plant.PlantName))
        {
            Debug.LogWarning($"植物 '{plant.PlantName}' 已在蒐藏中");
            return false;
        }

        collectedPlants.Add(plant);
        collectedPlantNames.Add(plant.PlantName);
        SaveCollection();
        CollectionChanged?.Invoke();
        Debug.Log($"已添加 '{plant.PlantName}' 到蒐藏");
        return true;
    }

    /// <summary>
    /// 移除植物從蒐藏
    /// </summary>
    public bool RemovePlant(Plant plant)
    {
        if (plant == null) return false;

        int removeIndex = collectedPlants.FindIndex(p => p != null && p.PlantName == plant.PlantName);
        if (removeIndex >= 0)
        {
            collectedPlants.RemoveAt(removeIndex);
            collectedPlantNames.Remove(plant.PlantName);
            SaveCollection();
            CollectionChanged?.Invoke();
            Debug.Log($"已移除 '{plant.PlantName}' 從蒐藏");
            return true;
        }
        return false;
    }

    /// <summary>
    /// 檢查植物是否已蒐藏
    /// </summary>
    public bool IsCollected(Plant plant)
    {
        return plant != null && collectedPlantNames.Contains(plant.PlantName);
    }

    /// <summary>
    /// 獲取所有蒐藏的植物
    /// </summary>
    public List<Plant> GetCollectedPlants()
    {
        return new List<Plant>(collectedPlants);
    }

    /// <summary>
    /// 獲取蒐藏數量
    /// </summary>
    public int GetCollectionCount()
    {
        return collectedPlants.Count;
    }

    /// <summary>
    /// 清空蒐藏
    /// </summary>
    public void ClearCollection()
    {
        collectedPlants.Clear();
        collectedPlantNames.Clear();
        SaveCollection();
        CollectionChanged?.Invoke();
        Debug.Log("蒐藏已清空");
    }

    /// <summary>
    /// 保存蒐藏到本地
    /// </summary>
    private void SaveCollection()
    {
        SaveSystem.Instance.SaveCollection(collectedPlants);
    }

    /// <summary>
    /// 從本地加載蒐藏
    /// </summary>
    private void LoadCollection()
    {
        var plants = SaveSystem.Instance.LoadCollection();
        if (plants != null)
        {
            collectedPlants = plants;
            foreach (var plant in plants)
            {
                if (plant != null)
                {
                    collectedPlantNames.Add(plant.PlantName);
                }
            }
        }
    }
}
