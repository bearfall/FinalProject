using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 顯示已蒐藏植物的文字清單，點擊項目時顯示該植物卡片。
/// </summary>
public class CollectionListView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform contentRoot;
    [SerializeField] private DrawCard drawCard;
    [SerializeField] private Button itemButtonPrefab;
    [SerializeField] private TextMeshProUGUI emptyText;
    [SerializeField] private GameObject listRoot;
    [SerializeField] private Button toggleListButton;
    [SerializeField] private Button resetListButton;
    [SerializeField] private bool hideListOnStart;

    [Header("Generated Item Style")]
    [SerializeField] private TMP_FontAsset fontAsset;
    [SerializeField] private int fontSize = 28;
    [SerializeField] private Color textColor = Color.white;

    private readonly List<GameObject> spawnedItems = new List<GameObject>();
    private PlantCollection plantCollection;
    private bool isListVisible = true;

    private void Awake()
    {
        if (contentRoot == null)
        {
            contentRoot = transform;
        }

        if (drawCard == null)
        {
            drawCard = FindAnyObjectByType<DrawCard>();
        }

        if (listRoot == null)
        {
            listRoot = gameObject;
        }
    }

    private void Start()
    {
        plantCollection = PlantCollection.Instance;

        if (plantCollection == null)
        {
            Debug.LogError("PlantCollection 不存在，無法顯示蒐藏清單");
            return;
        }

        if (toggleListButton != null)
        {
            toggleListButton.onClick.AddListener(ToggleList);
        }

        if (resetListButton != null)
        {
            resetListButton.onClick.AddListener(ResetCollectionList);
        }

        plantCollection.CollectionChanged += Refresh;
        SetListVisible(!hideListOnStart);
        Refresh();
    }

    private void OnDestroy()
    {
        if (plantCollection != null)
        {
            plantCollection.CollectionChanged -= Refresh;
        }

        if (toggleListButton != null)
        {
            toggleListButton.onClick.RemoveListener(ToggleList);
        }

        if (resetListButton != null)
        {
            resetListButton.onClick.RemoveListener(ResetCollectionList);
        }
    }

    public void ToggleList()
    {
        SetListVisible(!isListVisible);
    }

    public void ShowList()
    {
        SetListVisible(true);
    }

    public void HideList()
    {
        SetListVisible(false);
    }

    public void ResetCollectionList()
    {
        if (plantCollection == null)
            plantCollection = PlantCollection.Instance;

        if (plantCollection == null)
        {
            Debug.LogWarning("CollectionListView cannot reset list because PlantCollection is missing.");
            return;
        }

        plantCollection.ClearCollection();
        Refresh();
    }

    public void Refresh()
    {
        if (plantCollection == null)
            return;

        ClearItems();

        List<Plant> plants = plantCollection.GetCollectedPlants();
        bool hasPlants = plants.Count > 0;

        if (emptyText != null)
        {
            emptyText.gameObject.SetActive(!hasPlants);
            emptyText.text = "尚未蒐藏植物";
        }

        foreach (Plant plant in plants)
        {
            if (plant == null)
                continue;

            Button itemButton = CreateItemButton();
            SetItemText(itemButton, plant.PlantName);

            Plant selectedPlant = plant;
            itemButton.onClick.AddListener(() => ShowPlant(selectedPlant));
        }
    }

    private Button CreateItemButton()
    {
        Button itemButton;
        if (itemButtonPrefab != null)
        {
            itemButton = Instantiate(itemButtonPrefab, contentRoot);
        }
        else
        {
            itemButton = CreateDefaultItemButton();
        }

        itemButton.gameObject.SetActive(true);
        itemButton.onClick.RemoveAllListeners();
        spawnedItems.Add(itemButton.gameObject);
        return itemButton;
    }

    private Button CreateDefaultItemButton()
    {
        GameObject itemObject = new GameObject("Collected Plant Item", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        itemObject.transform.SetParent(contentRoot, false);

        RectTransform itemRect = itemObject.GetComponent<RectTransform>();
        itemRect.anchorMin = new Vector2(0f, 1f);
        itemRect.anchorMax = new Vector2(1f, 1f);
        itemRect.pivot = new Vector2(0.5f, 1f);
        itemRect.sizeDelta = new Vector2(0f, 40f);

        Image background = itemObject.GetComponent<Image>();
        background.color = Color.clear;
        background.raycastTarget = true;

        LayoutElement layoutElement = itemObject.GetComponent<LayoutElement>();
        layoutElement.preferredHeight = 40f;

        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(itemObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null)
        {
            text.font = fontAsset;
        }

        text.fontSize = fontSize;
        text.color = textColor;
        text.alignment = TextAlignmentOptions.Left;
        text.raycastTarget = false;

        return itemObject.GetComponent<Button>();
    }

    private void SetItemText(Button itemButton, string plantName)
    {
        TextMeshProUGUI itemText = itemButton.GetComponentInChildren<TextMeshProUGUI>();
        if (itemText != null)
        {
            itemText.text = plantName;
        }
    }

    private void ShowPlant(Plant plant)
    {
        if (drawCard == null)
        {
            Debug.LogWarning("CollectionListView 尚未設定 DrawCard，無法顯示植物卡片");
            return;
        }

        drawCard.ShowPlant(plant);
    }

    private void ClearItems()
    {
        foreach (GameObject item in spawnedItems)
        {
            if (item != null)
            {
                Destroy(item);
            }
        }

        spawnedItems.Clear();
    }

    private void SetListVisible(bool visible)
    {
        isListVisible = visible;

        if (listRoot != null)
        {
            listRoot.SetActive(visible);
        }

        if (visible)
        {
            Refresh();
        }
    }
}
