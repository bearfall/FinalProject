# 植物學習軟體 - 使用指南

## 系統架構

本系統包含以下主要模組：

### 1. **Plant.cs** - 植物資料
- 使用Scriptable Object儲存植物資訊
- 包含：名稱、分類、介紹、圖片、學名、棲息地

### 2. **PlantDatabase.cs** - 植物資料庫
- 管理所有可用的植物
- 提供隨機抽取植物功能
- 支援按分類搜尋

### 3. **PlantCollection.cs** - 蒐藏系統
- 管理使用者收藏的植物
- 自動同步存檔系統
- 支援快速查詢是否已蒐藏

### 4. **SaveSystem.cs** - 存檔系統
- 自動儲存/載入蒐藏資訊
- 使用JSON格式存檔
- 存檔位置：Application.persistentDataPath/PlantLibrary

### 5. **DrawCard.cs** - UI控制器
- 負責抽卡和UI更新
- 連接所有系統

### 6. **PlantData.cs** - 序列化資料結構
- 用於JSON存檔的資料格式

---

## 快速設置步驟

### Step 1: 建立場景結構
1. 在Unity場景中建立以下空物體：
   - `PlantDatabase` - 掛上 `PlantDatabase.cs` 腳本
   - `PlantCollection` - 掛上 `PlantCollection.cs` 和 `SaveSystem.cs` 腳本
   - `DrawCardController` - 掛上 `DrawCard.cs` 腳本

2. 在Inspector中設置為`DontDestroyOnLoad`（已在代碼中自動設置）

### Step 2: 建立植物資料
1. 右鍵 → Create → Plants → Create Plant
2. 命名為 `Plant_玫瑰` 等
3. 在Inspector中填入以下資訊：
   - Plant Name: 玫瑰
   - Category: 灌木
   - Description: 玫瑰是薔薇科...
   - Scientific Name: Rosa spp.
   - Habitat: 溫帶地區
   - Plant Image: 拖入植物圖片

### Step 3: 設置PlantDatabase
1. 選擇 `PlantDatabase` 遊戲物體
2. 在Inspector中，將所有Plant資料拖入 `All Plants` 列表

### Step 4: 設置UI
在DrawCard的Inspector中設置以下UI引用：
- Draw Button: 抽卡按鈕
- Card Image: 植物圖片顯示
- Plant Name Text: 植物名稱
- Category Text: 分類
- Description Text: 介紹
- Scientific Name Text: 學名
- Habitat Text: 棲息地
- Collect Button: 加入蒐藏按鈕
- Collect Button Text: 按鈕文字
- Collection Count Text: 蒐藏計數顯示

### Step 5: 測試
按下Play按鈕測試系統

---

## 功能說明

### 抽卡系統
```csharp
DrawCard script 會在啟動時：
1. 隨機抽取一張植物卡
2. 顯示植物的所有資訊
3. 檢查是否已蒐藏（更新按鈕狀態）
4. 顯示蒐藏計數
```

### 蒐藏系統
```csharp
使用者按下「加入蒐藏」按鈕時：
1. 新增植物到蒐藏列表
2. 自動保存到存檔
3. 按鈕狀態更新為「已蒐藏 ★」
4. 蒐藏計數增加
```

### 存檔系統
```csharp
自動保存以下資訊：
- 所有蒐藏的植物名稱
- 蒐藏日期
- 植物的所有詳細資訊

存檔位置：
- Windows: C:\Users\[用戶名]\AppData\LocalLow\[公司名]\[遊戲名]\PlantLibrary
- Mac/Linux: ~/.config/unity3d/[公司名]/[遊戲名]/PlantLibrary
```

---

## 主要API

### PlantDatabase
```csharp
PlantDatabase.Instance.GetRandomPlant();           // 隨機抽取植物
PlantDatabase.Instance.GetPlantByName("玫瑰");     // 根據名稱獲取
PlantDatabase.Instance.GetPlantsByCategory("灌木"); // 根據分類獲取
PlantDatabase.Instance.GetAllPlants();             // 獲取所有植物
PlantDatabase.Instance.GetAllCategories();         // 獲取所有分類
PlantDatabase.Instance.GetPlantCount();            // 植物總數
```

### PlantCollection
```csharp
PlantCollection.Instance.AddPlant(plant);          // 新增植物
PlantCollection.Instance.RemovePlant(plant);       // 移除植物
PlantCollection.Instance.IsCollected(plant);       // 檢查是否已蒐藏
PlantCollection.Instance.GetCollectedPlants();     // 獲取所有蒐藏
PlantCollection.Instance.GetCollectionCount();     // 蒐藏計數
PlantCollection.Instance.ClearCollection();        // 清空蒐藏
```

### SaveSystem
```csharp
SaveSystem.Instance.SaveCollection(plants);        // 手動保存
SaveSystem.Instance.LoadCollection();              // 手動載入
SaveSystem.Instance.HasSaveData();                 // 檢查是否有存檔
SaveSystem.Instance.DeleteSaveData();              // 刪除存檔
SaveSystem.Instance.GetSavePath();                 // 獲取存檔路徑
```

---

## 擴展功能建議

### 1. 蒐藏頁面
```csharp
// 顯示所有蒐藏的植物列表
List<Plant> collected = PlantCollection.Instance.GetCollectedPlants();
```

### 2. 按分類篩選
```csharp
// 只能抽取特定分類的植物
List<Plant> herbs = PlantDatabase.Instance.GetPlantsByCategory("草本");
Plant random = herbs[Random.Range(0, herbs.Count)];
```

### 3. 統計頁面
```csharp
// 顯示蒐藏進度
int collected = PlantCollection.Instance.GetCollectionCount();
int total = PlantDatabase.Instance.GetPlantCount();
float progress = (float)collected / total * 100f;
```

### 4. 搜尋功能
```csharp
// 根據名稱搜尋
Plant found = PlantDatabase.Instance.GetPlantByName(searchText);
```

---

## 常見問題

### Q: 存檔位置在哪？
A: 使用 `SaveSystem.Instance.GetSavePath()` 查詢具體路徑

### Q: 如何重置蒐藏？
A: `PlantCollection.Instance.ClearCollection();`

### Q: 如何使用Resources資料夾自動加載植物？
A: 在Assets下建立 `Resources/Plants` 資料夾，把植物放進去
   然後調用 `PlantDatabase.Instance.LoadPlantsFromResources();`

### Q: 蒐藏包含圖片嗎？
A: 不包含。只儲存植物資訊文本。圖片需在遊戲啟動時重新連接

### Q: 可以同時多人遊玩嗎？
A: 目前系統單機專用。多人需要額外網路功能

---

## 注意事項

✓ SaveSystem 和 PlantCollection 都在Awake時調用 `DontDestroyOnLoad`
✓ 確保場景中只有一個PlantDatabase、PlantCollection和SaveSystem實例
✓ 建議在最開始的場景建立這些系統管理器
✓ 所有操作都會自動同步存檔

---

## 下一步

1. 創建至少5個植物Scriptable Objects
2. 設置PlantDatabase並添加植物
3. 在場景中配置UI控制器
4. 測試抽卡和蒐藏功能
5. 創建蒐藏頁面UI（可參考本指南的擴展功能）

祝你開發順利！🌿
