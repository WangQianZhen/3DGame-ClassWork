# Lesson 01
基於簡報自行整合（未取得教師 C# 及 AI_Prompt.md）。保留原有被動 SpecialAbilityData 資產及重複升級行為，修正 RapidFireAbility 的 sealed override 編譯衝突。PlayerUpgradeStats 在 Awake 自動補掛 PlayerAbilities。原有三選一管理器與物件池不變。

## Unity 驗收
1. 開啟 developer，確認 Console 無編譯錯誤。
2. 不加入 Orbit 時，測試移動、升級、屬性、武器槽及直線投射物、物件池。
3. Assets > Create > Survivor > Special Abilities > Orbit，建立 SO（預設半徑 3、角速度 180）。可直接加入 LevelUpRewardController 的 Rewards，或建立 Special Ability Reward 並設定 Ability。勿同時加入兩種入口。
4. 測試升級取得後投射物環繞玩家、命中、壽命、回收；不得再次取得相同 Orbit 資產。原有投射物不改變，僅新生成投射物使用環繞策略。
5. 測試死亡、重新開始、暫停及回收後無殘留策略。

尚未在 Unity Editor 執行編譯或 Play Mode；需本機確認。