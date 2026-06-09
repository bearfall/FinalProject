using UnityEngine;

/// <summary>
/// 植物資料 Scriptable Object
/// 儲存單個植物的所有相關資訊
/// </summary>
[CreateAssetMenu(fileName = "Plant_", menuName = "Plants/Create Plant")]
public class Plant : ScriptableObject
{
    [SerializeField] private string plantName;
    [SerializeField] private string category;
    [SerializeField] private string description;
    [SerializeField] private Sprite plantImage;
    [SerializeField] private string scientificName;
    [SerializeField] private string habitat;

    public string PlantName => plantName;
    public string Category => category;
    public string Description => description;
    public Sprite PlantImage => plantImage;
    public string ScientificName => scientificName;
    public string Habitat => habitat;

    public void SetData(string name, string cat, string desc, Sprite image = null, string sciName = "", string hab = "")
    {
        plantName = name;
        category = cat;
        description = desc;
        plantImage = image;
        scientificName = sciName;
        habitat = hab;
    }
}
