using System;

/// <summary>
/// 用於序列化的植物資料結構
/// </summary>
[Serializable]
public class PlantData
{
    public string plantName;
    public string category;
    public string description;
    public string scientificName;
    public string habitat;
    public DateTime addedDate;

    public PlantData(Plant plant)
    {
        plantName = plant.PlantName;
        category = plant.Category;
        description = plant.Description;
        scientificName = plant.ScientificName;
        habitat = plant.Habitat;
        addedDate = System.DateTime.Now;
    }
}
