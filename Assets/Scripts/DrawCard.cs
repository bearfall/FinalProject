using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using TMPro;
using System;

/// <summary>
/// 抽卡系統控制器
/// 管理植物卡片的抽取和UI顯示
/// </summary>
public class DrawCard : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button drawButton;
    [SerializeField] private GameObject cardViewRoot;
    [SerializeField] private GameObject cardRoot;
    [FormerlySerializedAs("cardImage")]
    [SerializeField] private Image cardBackgroundImage;
    [SerializeField] private Image plantImage;
    [SerializeField] private TextMeshProUGUI plantNameText;
    [SerializeField] private TextMeshProUGUI categoryText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI scientificNameText;
    [SerializeField] private TextMeshProUGUI habitatText;
    [SerializeField] private Button collectButton;
    [SerializeField] private TextMeshProUGUI collectButtonText;
    [SerializeField] private TextMeshProUGUI collectionCountText;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button resetTodayFirstCardButton;

    [Header("Home View References")]
    [SerializeField] private GameObject homeViewRoot;
    [SerializeField] private Image homePlantImage;
    [SerializeField] private TextMeshProUGUI homePlantNameText;
    [SerializeField] private TextMeshProUGUI homeCategoryText;
    [SerializeField] private TextMeshProUGUI homeDescriptionText;
    [SerializeField] private TextMeshProUGUI homeScientificNameText;
    [SerializeField] private TextMeshProUGUI homeHabitatText;

    [Header("Startup")]
    [SerializeField] private bool drawCardOnStart;

    private const string TodayFirstCardDateKey = "TodayFirstCardDate";
    private const string TodayFirstCardPlantNameKey = "TodayFirstCardPlantName";

    private Plant currentPlant;
    private PlantDatabase plantDatabase;
    private PlantCollection plantCollection;
    private Sprite initialCardBackgroundSprite;
    private bool hasDrawnCardThisSession;

    private void Start()
    {
        // 初始化系統
        plantDatabase = PlantDatabase.Instance;
        plantCollection = PlantCollection.Instance;
        if (cardRoot == null && cardBackgroundImage != null)
        {
            cardRoot = cardBackgroundImage.gameObject;
        }
        initialCardBackgroundSprite = cardBackgroundImage != null ? cardBackgroundImage.sprite : null;

        if (plantDatabase == null)
        {
            Debug.LogError("PlantDatabase 不存在，請確保場景中有PlantDatabase遊戲物體");
            return;
        }

        if (plantCollection == null)
        {
            Debug.LogError("PlantCollection 不存在，請確保場景中有PlantCollection遊戲物體");
            return;
        }

        // 綁定按鈕事件
        if (drawButton != null)
        {
            drawButton.onClick.AddListener(DrawNewCard);
        }

        if (collectButton != null)
        {
            collectButton.onClick.AddListener(ToggleCollection);
        }

        if (homeButton != null)
        {
            homeButton.onClick.AddListener(ShowTodayFirstCard);
        }

        if (resetTodayFirstCardButton != null)
        {
            resetTodayFirstCardButton.onClick.AddListener(ResetTodayFirstCard);
        }

        if (drawCardOnStart)
        {
            DrawNewCard();
        }
        else
        {
            ClearCurrentCard();
            UpdateCollectionCount();
        }
    }

    private void OnDestroy()
    {
        if (drawButton != null)
            drawButton.onClick.RemoveListener(DrawNewCard);

        if (collectButton != null)
            collectButton.onClick.RemoveListener(ToggleCollection);

        if (homeButton != null)
            homeButton.onClick.RemoveListener(ShowTodayFirstCard);

        if (resetTodayFirstCardButton != null)
            resetTodayFirstCardButton.onClick.RemoveListener(ResetTodayFirstCard);
    }

    /// <summary>
    /// 抽取新卡片
    /// </summary>
    public void DrawNewCard()
    {
        Plant drawnPlant = plantDatabase.GetRandomPlant();
        RememberSessionFirstCard(drawnPlant);
        ShowPlant(drawnPlant);
    }

    public void ShowTodayFirstCard()
    {
        Plant todayFirstPlant = GetTodayFirstCard();
        if (todayFirstPlant == null)
            return;

        ShowHomePlantInfo(todayFirstPlant);
    }

    public void ResetTodayFirstCard()
    {
        hasDrawnCardThisSession = false;
        PlayerPrefs.DeleteKey(TodayFirstCardDateKey);
        PlayerPrefs.DeleteKey(TodayFirstCardPlantNameKey);
        PlayerPrefs.Save();
        ClearHomePlantInfo();
    }

    public void ResetTodayFirstCardAndDraw()
    {
        ResetTodayFirstCard();
        DrawNewCard();
    }

    /// <summary>
    /// 顯示指定植物的卡片
    /// </summary>
    public void ShowPlant(Plant plant)
    {
        currentPlant = ResolvePlantFromDatabase(plant);
        if (currentPlant != null)
        {
            SetCardActive(true);
            UpdateUI();
            Debug.Log($"已抽取植物: {currentPlant.PlantName}");
        }
        else
        {
            Debug.LogWarning("無法抽取植物，請確保資料庫中有植物");
        }
    }

    /// <summary>
    /// 更新UI顯示
    /// </summary>
    private void UpdateUI()
    {
        if (currentPlant == null) return;

        // 更新植物資訊
        if (plantNameText != null)
            plantNameText.text = currentPlant.PlantName;

        if (categoryText != null)
            categoryText.text = $"分類: {currentPlant.Category}";

        if (descriptionText != null)
            descriptionText.text = currentPlant.Description;

        if (scientificNameText != null)
            scientificNameText.text = $"學名: {currentPlant.ScientificName}";

        if (habitatText != null)
            habitatText.text = $"棲息地: {currentPlant.Habitat}";

        if (plantImage != null)
        {
            plantImage.sprite = currentPlant.PlantImage;
            plantImage.enabled = currentPlant.PlantImage != null;
        }

        // 更新收藏按鈕狀態
        UpdateCollectButton();

        // 更新蒐藏計數
        UpdateCollectionCount();
    }

    /// <summary>
    /// 更新收藏按鈕狀態
    /// </summary>
    private void UpdateCollectButton()
    {
        bool isCollected = plantCollection.IsCollected(currentPlant);
        
        if (collectButtonText != null)
        {
            collectButtonText.text = isCollected ? "已蒐藏 ★" : "加入蒐藏 ☆";
        }

        if (collectButton != null)
        {
            collectButton.interactable = true;

            // 可根據是否已蒐藏改變按鈕顏色
            ColorBlock colors = collectButton.colors;
            colors.normalColor = isCollected ? new Color(1f, 0.84f, 0f) : Color.white;
            collectButton.colors = colors;
        }
    }

    /// <summary>
    /// 更新蒐藏計數顯示
    /// </summary>
    private void UpdateCollectionCount()
    {
        if (collectionCountText != null)
        {
            int count = plantCollection.GetCollectionCount();
            collectionCountText.text = $"蒐藏: {count}";
        }
    }

    /// <summary>
    /// 切換收藏狀態
    /// </summary>
    private void ToggleCollection()
    {
        if (currentPlant == null) return;

        bool isCollected = plantCollection.IsCollected(currentPlant);
        
        if (isCollected)
        {
            plantCollection.RemovePlant(currentPlant);
        }
        else
        {
            plantCollection.AddPlant(currentPlant);
        }

        UpdateUI();
    }

    /// <summary>
    /// 獲取當前卡片
    /// </summary>
    public Plant GetCurrentPlant()
    {
        return currentPlant;
    }

    private Plant ResolvePlantFromDatabase(Plant plant)
    {
        if (plant == null || plantDatabase == null)
            return plant;

        Plant databasePlant = plantDatabase.GetPlantByName(plant.PlantName);
        return databasePlant != null ? databasePlant : plant;
    }

    private void SetCardActive(bool isActive)
    {
        if (cardViewRoot != null)
        {
            cardViewRoot.SetActive(isActive);
        }

        if (cardRoot != null)
        {
            cardRoot.SetActive(isActive);
        }
    }

    private void ClearCurrentCard()
    {
        currentPlant = null;

        if (plantImage != null)
        {
            plantImage.sprite = null;
            plantImage.enabled = false;
        }

        if (cardBackgroundImage != null)
            cardBackgroundImage.sprite = initialCardBackgroundSprite;

        if (plantNameText != null)
            plantNameText.text = string.Empty;

        if (categoryText != null)
            categoryText.text = string.Empty;

        if (descriptionText != null)
            descriptionText.text = string.Empty;

        if (scientificNameText != null)
            scientificNameText.text = string.Empty;

        if (habitatText != null)
            habitatText.text = string.Empty;

        if (collectButton != null)
            collectButton.interactable = false;

        if (collectButtonText != null)
            collectButtonText.text = "加入蒐藏 ☆";
    }

    private void RememberTodayFirstCard(Plant plant)
    {
        if (HasTodayFirstCard())
            return;

        SaveTodayFirstCard(plant);
    }

    private void RememberSessionFirstCard(Plant plant)
    {
        if (hasDrawnCardThisSession)
            return;

        hasDrawnCardThisSession = true;
        SaveTodayFirstCard(plant);
    }

    private void ShowHomePlantInfo(Plant plant)
    {
        Plant resolvedPlant = ResolvePlantFromDatabase(plant);
        if (resolvedPlant == null)
            return;

        if (homeViewRoot != null)
        {
            homeViewRoot.SetActive(true);
        }

        if (homePlantNameText != null)
            homePlantNameText.text = resolvedPlant.PlantName;

        if (homeCategoryText != null)
            homeCategoryText.text = resolvedPlant.Category;

        if (homeDescriptionText != null)
            homeDescriptionText.text = resolvedPlant.Description;

        if (homeScientificNameText != null)
            homeScientificNameText.text = resolvedPlant.ScientificName;

        if (homeHabitatText != null)
            homeHabitatText.text = resolvedPlant.Habitat;

        if (homePlantImage != null)
        {
            homePlantImage.sprite = resolvedPlant.PlantImage;
            homePlantImage.enabled = resolvedPlant.PlantImage != null;
        }
    }

    private void ClearHomePlantInfo()
    {
        if (homePlantNameText != null)
            homePlantNameText.text = string.Empty;

        if (homeCategoryText != null)
            homeCategoryText.text = string.Empty;

        if (homeDescriptionText != null)
            homeDescriptionText.text = string.Empty;

        if (homeScientificNameText != null)
            homeScientificNameText.text = string.Empty;

        if (homeHabitatText != null)
            homeHabitatText.text = string.Empty;

        if (homePlantImage != null)
        {
            homePlantImage.sprite = null;
            homePlantImage.enabled = false;
        }
    }

    private void SaveTodayFirstCard(Plant plant)
    {
        if (plant == null)
            return;

        PlayerPrefs.SetString(TodayFirstCardDateKey, DateTime.Now.ToString("yyyy-MM-dd"));
        PlayerPrefs.SetString(TodayFirstCardPlantNameKey, plant.PlantName);
        PlayerPrefs.Save();
    }

    private Plant GetTodayFirstCard()
    {
        if (!HasTodayFirstCard())
            return null;

        string plantName = PlayerPrefs.GetString(TodayFirstCardPlantNameKey, string.Empty);
        if (string.IsNullOrEmpty(plantName))
            return null;

        Plant plant = plantDatabase.GetPlantByName(plantName);
        if (plant == null)
        {
            PlayerPrefs.DeleteKey(TodayFirstCardDateKey);
            PlayerPrefs.DeleteKey(TodayFirstCardPlantNameKey);
            PlayerPrefs.Save();
        }

        return plant;
    }

    private bool HasTodayFirstCard()
    {
        string savedDate = PlayerPrefs.GetString(TodayFirstCardDateKey, string.Empty);
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        return savedDate == today && PlayerPrefs.HasKey(TodayFirstCardPlantNameKey);
    }
}
