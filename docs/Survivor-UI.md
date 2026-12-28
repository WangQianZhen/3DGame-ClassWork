# Survivor UI 視覺改版

設計方向：深藍戰術介面、薄荷綠主要操作、橙黃攻擊、綠色恢復、藍色速度與紫色特殊能力。保持 3D SURVIVOR 原本名稱與遊戲機制。

- TitleScene：原創雷達視覺、左對齊主標及開始按鈕、WASD／ESC 操作提示。
- SampleScene：左上生命、經驗與等級；上中固定錨點的存活計時器。取消舊的 300pt 文字搭配 0.1 倍縮放，改為實際文字尺寸及 Best Fit。
- AreaBonusCard：六款原創能力圖示、能力分類／名稱／數值／描述／選擇，各有獨立可調整區域。自訂獎勵圖示優先使用，沒有圖示時才依類別取用內建圖示。
- ResultUIRoot：戰鬥結算標題、集中擊殺圖示區、四項數值與重新開始／返回標題。
- PauseMenu：繼續為主要操作，重新開始與返回標題為次要操作。
- Assets/Resources/SurvivorUI：本次原創背景及圖示，使用 Unity Sprite Importer；Panel、Button、Secondary、Track 為 9-slice，避免變形。場景與 Prefab 仍可在 Inspector 修改。
- 保留原有 CardSlotTween、ButtonHoverTween、玩家傷害、所有升級抽選和事件連接。

驗收：從 TitleScene 進入遊戲，檢查 1920×1080、1280×720、1024×768 的 HUD／卡片文字；升級時確認底圖和卡片依序入場、Hover、點選及連續升級；死亡後確認結算與擊殺圖示，測試 ESC暫停、繼續、重新開始及返回標題。
