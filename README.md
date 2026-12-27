# 雲階 Cloud Steps｜Unity 作業 8
林彥甫 · 412262383 · Unity 6000.0.78f1 · 2D URP

[GitHub 專案](https://github.com/dosmond20504/1151VR-HW8-412262383-LinYenFu)

## 開始遊戲
用 Unity Hub 開啟此專案，雙擊 `Assets/Scenes/GameScene.unity` 並按 Play。控制橘貓沿著十座雲階往上跳，碰到山頂的紅旗即可過關。原本的 SampleScene 保留為空白範本。

| 操作 | 按鍵 |
| --- | --- |
| 左右移動 | ←、→ 或 A、D |
| 跳躍 | 站在雲上按 Space |
| 過關後再玩一次 | 點一下過關畫面或按 Enter |
| 掉出起點下方 | 自動重新開始 |

## 製作流程
1. 在 GameScene 放入原創背景、角色和旗子。角色使用 Dynamic Rigidbody2D，Gravity Scale 設為 3，以 Circle Collider 2D 偵測接觸並鎖住 Z 軸旋轉。
2. 以 Cloud Prefab 排出十座平台。雲朵使用 Static Rigidbody2D、Box Collider 2D 與 Platform Effector 2D，貓咪可從下方穿過，從上方落地。
3. PlayerController 讀取方向與空白鍵，在 FixedUpdate 設定水平速度，只有腳下有支撐時才以 AddForce 向上跳。左右移動時用 localScale.x 翻面。
4. 將 cat_walk1、cat_walk2、cat_walk3 組成 Walk 動畫，以 Animator Controller 在走路與待機間切換。SkyView 在 LateUpdate 只同步相機 Y，保留水平位置與高度偏移。
5. 終點旗使用 Trigger。PlayerController 辨識 GoalFlag 後載入 ClearScene，點擊可回到 GameScene。兩個場景均已加入建置清單。

## 繳交紀錄
專案截圖及 YouTube 實機影片：待錄製後補上。建議錄到左右走動、跨越雲階、碰旗，以及從過關畫面返回起點。
