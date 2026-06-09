using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 植物資料庫管理器
/// 管理所有可用的植物資料
/// </summary>
public class PlantDatabase : MonoBehaviour
{
    [SerializeField] private List<Plant> allPlants = new List<Plant>();
    private static PlantDatabase instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static PlantDatabase Instance => instance;

    /// <summary>
    /// 設置植物列表（在Inspector中配置）
    /// </summary>
    public void SetPlants(List<Plant> plants)
    {
        allPlants = plants;
    }

    /// <summary>
    /// 自動加載Assets/Resources/Plants中的所有Plant Scriptable Objects
    /// </summary>
    public void LoadPlantsFromResources()
    {
        allPlants.Clear();
        Plant[] plants = Resources.LoadAll<Plant>("Plants");
        allPlants.AddRange(plants);
        Debug.Log($"從Resources加載了 {plants.Length} 個植物");
    }

    /// <summary>
    /// 獲取所有植物
    /// </summary>
    public List<Plant> GetAllPlants()
    {
        return new List<Plant>(allPlants);
    }

    /// <summary>
    /// 隨機抽取一個植物
    /// </summary>
    public Plant GetRandomPlant()
    {
        if (allPlants.Count == 0)
        {
            Debug.LogWarning("植物列表為空");
            return null;
        }
        return allPlants[Random.Range(0, allPlants.Count)];
    }

    /// <summary>
    /// 根據名稱獲取植物
    /// </summary>
    public Plant GetPlantByName(string name)
    {
        return allPlants.Find(p => p.PlantName == name);
    }

    /// <summary>
    /// 根據分類獲取植物列表
    /// </summary>
    public List<Plant> GetPlantsByCategory(string category)
    {
        return allPlants.FindAll(p => p.Category == category);
    }

    /// <summary>
    /// 獲取植物總數
    /// </summary>
    public int GetPlantCount()
    {
        return allPlants.Count;
    }

    /// <summary>
    /// 獲取所有分類
    /// </summary>
    public List<string> GetAllCategories()
    {
        HashSet<string> categories = new HashSet<string>();
        foreach (var plant in allPlants)
        {
            categories.Add(plant.Category);
        }
        return new List<string>(categories);
    }
}
