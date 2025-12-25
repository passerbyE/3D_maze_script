# playerThing (Unity subfolder)

這個資料夾是 3Dmaze_urp 專案中的 `Assets/playerThing`，包含玩家相關的腳本、Prefab、材質與動畫等資源，保留了所有 `.meta` 檔以維持 Unity 連結。

## 內容概覽
- `codeFile/`：玩家與鏡頭、UI、場景控制等 C# 腳本
- `player_outfit_and_totle/`：玩家外觀、動畫、Prefab
- `UI/`：UI Prefab 與資源
- `music/`：BGM 的 meta

## 使用方式
1. 將整個 `playerThing` 放入你的 Unity 專案的 `Assets/` 底下（路徑建議保持為 `Assets/playerThing`）。
2. 保留所有 `.meta` 檔，確保引用關係正確。
3. 如有跨資料夾引用（例如專案其他資源），請在你的專案中補齊相依項目。

## 版本控制
此資料夾可以獨立作為 Git 倉庫上傳到 GitHub，只包含本資料夾內容，避免整個專案過大造成推送困難。