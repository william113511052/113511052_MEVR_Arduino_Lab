# Arduino × Unity VR 雙向控制專題

本專案透過 **USB Serial（115200 baud）** 建立 Arduino Uno 與 Unity VR 場景的即時雙向通訊：
- **Arduino → VR**：使用 **4×4 矩陣鍵盤** 即時控制 Unity VR 場景中的方塊（移動、旋轉、縮放、變色、歸位）。
- **VR → Arduino**：在 Unity VR 場景中抓取指針尖端（`Tip`）於 **XY 平面旋轉（0°～180°）**，即時驅動實體 **SG-90 伺服馬達** 同步轉動。
- 支援 **XR Device Simulator**，無需實體 VR 頭盔即可直接以鍵盤滑鼠操作測試。

## 專案架構

```text
ArduinoVR_HW/
├── Arduino/
│   └── vr_keypad_servo.ino      # Arduino 雙向通訊程式（4x4 鍵盤讀取 + SG-90 控制）
├── Assets/
│   ├── Scenes/                  # Unity VR 測試場景
│   └── Scripts/
│       ├── ArduinoVRBridge.cs   # 背景執行緒 Serial 雙向通訊與方塊/馬達控制
│       └── TipDialController.cs # VR 指針尖端抓取與 XY 平面 0°~180° 旋轉控制
├── Packages/                    # Unity 套件相依清單（含 XR Interaction Toolkit）
└── ProjectSettings/             # Unity 專案設定（含 .NET Framework 相容層級）
```

### 通訊協定（115200 baud, Newline `\n` 結尾）
- **Arduino → Unity**：`K:<按鍵字元>`（例如 `K:2`、`K:A`）
- **Unity → Arduino**：`M:<0~180 整數角度>`（例如 `M:90`、`M:135`）

## 硬體接線（Arduino Uno）

| 元件 | 接腳說明 | Arduino Uno 腳位 |
| :--- | :--- | :--- |
| **4×4 矩陣鍵盤** | 第 1～4 腳（Rows R1～R4） | `D9`, `D8`, `D7`, `D6` |
| **4×4 矩陣鍵盤** | 第 5～8 腳（Cols C1～C4） | `D5`, `D4`, `D3`, `D2` |
| **SG-90 伺服馬達** | 訊號線（橘 / 黃） | `D10` |
| **SG-90 伺服馬達** | 電源 VCC（紅） | `5V` |
| **SG-90 伺服馬達** | 接地 GND（棕 / 黑） | `GND` |

## 4×4 矩陣鍵盤功能對照

| 按鍵 | VR 方塊（`KeypadControlledCube`）動作 |
| :--- | :--- |
| `2` / `8` / `4` / `6` | 前進 / 後退 / 左移 / 右移 |
| `1` / `3` | 上升 / 下降 |
| `5` | 歸位（重置位置、角度、大小與顏色） |
| `A` / `B` / `C` | 切換為紅 / 藍 / 綠色 |
| `D` | 順時針旋轉 45° |
| `*` / `#` | 縮小 / 放大 |

## 開啟與執行步驟

### 1. 燒錄 Arduino 程式
1. 在 Arduino IDE 的 Library Manager 安裝 **`Adafruit Keypad`**（`Servo` 為內建函式庫）。
2. 開啟 `Arduino/vr_keypad_servo.ino`，選擇板子 **Arduino Uno** 與對應的 **COM Port** 並上傳。
3. 記下使用的 COM Port 編號（如 `COM3`），並**關閉 Serial Monitor**（避免佔用序列埠）。

### 2. 開啟 Unity 專案並執行
1. 打開 **Unity Hub**，點選 **`Add` → `Add project from disk`**，選擇本資料夾（`ArduinoVR_HW`）。
2. 第一次開啟時 Unity 會自動重建 `Library/` 與套件快取（約 2～5 分鐘）。
3. 開啟 `Assets/Scenes/` 內的場景檔（如 `SampleScene`）。
4. 點選 Hierarchy 中的 **`ArduinoManager`**，在 Inspector 將 `ArduinoVRBridge` 的 **`Port Name`** 改為本機的 COM Port 編號。
5. 確認 Unity `Project Settings → Player → Other Settings → Api Compatibility Level` 為 **`.NET Framework`**。
6. 按下 **Play（▶）** 即可進行雙向測試。

### 3. 免頭盔模擬操作（XR Device Simulator）
- **移動視角**：`W` `A` `S` `D` 移動，按住**滑鼠右鍵**轉動視角。
- **反控馬達**：按住 **`Space`** 移動滑鼠將右手射線對準指針紅色尖端（`Tip`），按 **`G`** 抓住並左右拖曳，實體 SG-90 即會同步轉動 `0°～180°`。
