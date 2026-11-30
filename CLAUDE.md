# 電梯門要開了 / DOORS OPENING

2–6 人合作低多邊形恐怖喜劇遊戲（Lethal Company / R.E.P.O. / PEAK 風格）。
玩家以電梯為基地，輪流進入各樓層搜刮；怪物「敲門者」會在電梯門外重播隊友過去的聲音，
玩家要用新問題驗證身分後再決定開不開門。目標：Steam 搶先體驗。獨立開發。

## 技術
- Unity 6.3 LTS（6000.3.29f1），URP 3D，新 Input System
- 兩台電腦（Windows 主力 / Mac 次要）必須同一版本，專案進行中不隨意升級
- 網路：Photon Fusion 或 Mirror（1 月雙人原型後決定）
- 語音：Photon Voice 或 Dissonance
- 地圖：以隨機種子生成，只同步種子；執行階段烘焙 NavMesh；即時光源 + Light Probe
- 房間：格狀模組化 Prefab，固定門口接點 + 標記點（戰利品、怪物生成、燈、道具）
- C# 命名空間：`DoorsOpening`

## 規則（給 Claude Code）
- 改動前先確認 Git 乾淨，重大修改前先提交。
- 不要碰、不要讀取 `Library/`、`Temp/`、`Logs/`、`UserSettings/`。
- 不要手動編輯 `.meta` 檔、場景（`.unity`）與 Prefab 的 YAML，除非明確要求；這類修改優先在 Unity 編輯器內完成。
- 不要新增或升級套件（Packages/manifest.json）而不先詢問。
- 程式放 `Assets/_Project/Scripts/`，依功能分資料夾（Player、Elevator、Monsters、Network、UI、Audio）。
- 檔名與類別名 PascalCase，私有欄位 `_camelCase`。
- 語音資料只存在記憶體，不寫入硬碟、不上傳；商店頁與設定需揭露。
- 回覆與註解使用繁體中文，程式識別字用英文。

## 目前階段
- 驗證關卡（2026/12–2027/01）：先做「敲門者 + 電梯門」原型，朋友玩了會緊張、爭吵、想再來一局才算通過。
- MVP 範圍：3 個樓層、約 5 種房間、1 隻怪物、4 種零件。
