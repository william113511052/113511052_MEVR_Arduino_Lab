using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

public class ArduinoVRBridge : MonoBehaviour
{
    [Header("1. Arduino 序列埠設定")]
    public string portName = "COM7"; // 請改成你電腦上的 COM 編號
    public int baudRate = 115200;

    [Header("2. 正向：4x4 矩陣按鈕 -> VR 方塊")]
    public Transform keypadControlledCube;
    public float moveStep = 0.2f;

    [Header("3. 反向：VR 指針 -> SG-90 伺服馬達")]
    public Transform motorControlHandle;
    public float sendInterval = 0.05f; // 每 50ms 最多送一次

    private SerialPort _serial;
    private Thread _readThread;
    private volatile bool _isRunning;
    private readonly ConcurrentQueue<char> _keyQueue = new ConcurrentQueue<char>();

    private Vector3 _cubeStartPos;
    private Renderer _cubeRenderer;
    private float _sendTimer;
    private int _lastSentAngle = -1;

    void Start()
    {
        if (keypadControlledCube != null)
        {
            _cubeStartPos = keypadControlledCube.position;
            _cubeRenderer = keypadControlledCube.GetComponent<Renderer>();
        }

        if (motorControlHandle != null)
        {
            // 起始角度對齊 Arduino 開機預設的 90 度
            motorControlHandle.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        OpenSerialPort();
    }

    private void OpenSerialPort()
    {
        try
        {
            _serial = new SerialPort(portName, baudRate);
            _serial.ReadTimeout = 100;
            _serial.NewLine = "\n";
            _serial.Open();

            _isRunning = true;
            _readThread = new Thread(ReadSerialLoop);
            _readThread.IsBackground = true;
            _readThread.Start();

            Debug.Log($"[ArduinoVRBridge] 已成功連線至 {portName}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[ArduinoVRBridge] 無法開啟 {portName}：{e.Message}");
        }
    }

    private void ReadSerialLoop()
    {
        while (_isRunning && _serial != null && _serial.IsOpen)
        {
            try
            {
                string line = _serial.ReadLine().Trim();
                if (line.StartsWith("K:") && line.Length >= 3)
                {
                    _keyQueue.Enqueue(line[2]);
                }
            }
            catch (TimeoutException) { /* 正常逾時，繼續等待 */ }
            catch (Exception) { /* 關閉連線時忽略 */ }
        }
    }

    void Update()
    {
        // 1. 正向處理：把背景收到的所有 4x4 按鍵依序套用到 VR 方塊
        while (_keyQueue.TryDequeue(out char key))
        {
            HandleKeypadInput(key);
        }
    }

    void LateUpdate()
    {
        if (motorControlHandle == null) return;

        float z = motorControlHandle.localEulerAngles.z;
        if (z > 270f) z = 0f;
        else if (z > 180f) z = 180f;

        motorControlHandle.localRotation = Quaternion.Euler(0f, 0f, z);

        if (_serial != null && _serial.IsOpen)
        {
            _sendTimer += Time.deltaTime;
            if (_sendTimer >= sendInterval)
            {
                _sendTimer = 0f;
                int angle = Mathf.RoundToInt(z); // 若馬達擺放方向相反，改成 180 - Mathf.RoundToInt(z)
                if (angle != _lastSentAngle)
                {
                    _lastSentAngle = angle;
                    try
                    {
                        _serial.WriteLine($"M:{angle}");
                        Debug.Log($"[VR -> Arduino] 傳送馬達角度: {angle}°");
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[ArduinoVRBridge] 傳送失敗：{e.Message}");
                    }
                }
            }
        }
    }

    private void HandleKeypadInput(char key)
    {
        if (keypadControlledCube == null) return;

        Debug.Log($"[Arduino -> VR] 收到按鍵: {key}");

        switch (key)
        {
            case '2': keypadControlledCube.Translate(Vector3.forward * moveStep, Space.World); break;
            case '8': keypadControlledCube.Translate(Vector3.back * moveStep, Space.World); break;
            case '4': keypadControlledCube.Translate(Vector3.left * moveStep, Space.World); break;
            case '6': keypadControlledCube.Translate(Vector3.right * moveStep, Space.World); break;
            case '1': keypadControlledCube.Translate(Vector3.up * moveStep, Space.World); break;
            case '3': keypadControlledCube.Translate(Vector3.down * moveStep, Space.World); break;
            case '5':
                keypadControlledCube.position = _cubeStartPos;
                keypadControlledCube.rotation = Quaternion.identity;
                keypadControlledCube.localScale = Vector3.one * 0.4f;
                if (_cubeRenderer != null) _cubeRenderer.material.color = Color.white;
                break;
            case 'A': if (_cubeRenderer != null) _cubeRenderer.material.color = Color.red; break;
            case 'B': if (_cubeRenderer != null) _cubeRenderer.material.color = Color.blue; break;
            case 'C': if (_cubeRenderer != null) _cubeRenderer.material.color = Color.green; break;
            case 'D': keypadControlledCube.Rotate(0f, 45f, 0f, Space.World); break;
            case '*':
                keypadControlledCube.localScale = Vector3.Max(keypadControlledCube.localScale * 0.85f, Vector3.one * 0.2f);
                break;
            case '#':
                keypadControlledCube.localScale = Vector3.Min(keypadControlledCube.localScale * 1.15f, Vector3.one * 1.2f);
                break;
        }
    }

    void OnDestroy()
    {
        _isRunning = false;
        if (_readThread != null && _readThread.IsAlive)
        {
            _readThread.Join(200);
        }
        if (_serial != null && _serial.IsOpen)
        {
            _serial.Close();
            _serial.Dispose();
        }
    }
}