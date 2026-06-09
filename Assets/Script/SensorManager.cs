using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

public class SensorManager : MonoBehaviour
{
    public static SensorManager Instance { get; private set; }

    [Header("Network")]
    public int listenPort = 8888;

    [Header("Threshold Suhu (DHT11) — °C")]
    public float plasmaTempAbove = 28f;
    public float cryoTempBelow   = 24f;

    [Header("Threshold Cahaya (LDR) — nilai mentah 0..4095")]
    public int darkThreshold   = 3500;
    public int brightThreshold = 2900;

    [Header("Debug / Tes tanpa ESP32")]
    public bool useKeyboardSimulation = false;

    public float Temperature { get; private set; } = 25f;
    public float Humidity    { get; private set; } = 50f;
    public int   Light       { get; private set; } = 1500;
    public bool  IsConnected { get; private set; }

    public bool ShadowRageActive { get; private set; }
    public bool RoomTooBright    { get; private set; }
    public RocketLauncher.RocketType CurrentRocketType { get; private set; }

    private Thread receiveThread;
    private UdpClient client;
    private volatile bool running;
    private readonly object dataLock = new object();
    private float rawTemp = 25f, rawHum = 50f;
    private int   rawLight = 1500;
    private bool  gotNewData;
    private float lastPacketTime;

    [Serializable]
    private class SensorPacket { public float temp; public int light; public float hum; }

    void Awake()
    {
        Debug.Log("[SensorManager] Awake — Instance sudah ada: " + (Instance != null));
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        StartListening();
    }

    void StartListening()
    {
        Debug.Log("[SensorManager] StartListening dipanggil, port: " + listenPort);
        try
        {
            client = new UdpClient(listenPort);
            client.EnableBroadcast = true;
            running = true;
            receiveThread = new Thread(ReceiveLoop) { IsBackground = true };
            receiveThread.Start();
            Debug.Log("[SensorManager] Socket berhasil dibuka di port " + listenPort);
        }
        catch (Exception e)
        {
            Debug.LogError("[SensorManager] GAGAL: " + e.Message);
        }
    }

    void ReceiveLoop()
    {
        Debug.Log("[SensorManager] ReceiveLoop thread started");
        IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
        while (running)
        {
            try
            {
                byte[] data = client.Receive(ref remote);
                string json = System.Text.Encoding.UTF8.GetString(data);
                Debug.Log("[SensorManager] Data diterima: " + json);
                SensorPacket p = JsonUtility.FromJson<SensorPacket>(json);
                if (p != null)
                {
                    lock (dataLock)
                    {
                        rawTemp    = p.temp;
                        rawLight   = p.light;
                        rawHum     = p.hum;
                        gotNewData = true;
                    }
                }
            }
            catch (Exception e)
            {
                if (running) Debug.LogError("[SensorManager] ReceiveLoop error: " + e.Message);
            }
        }
    }

    void Update()
    {
        if (useKeyboardSimulation)
        {
            SimulateWithKeyboard();
        }
        else
        {
            bool fresh = false;
            lock (dataLock)
            {
                if (gotNewData)
                {
                    Temperature = rawTemp;
                    Humidity    = rawHum;
                    Light       = rawLight;
                    gotNewData  = false;
                    fresh       = true;
                }
            }
            if (fresh) lastPacketTime = Time.realtimeSinceStartup;
            IsConnected = (Time.realtimeSinceStartup - lastPacketTime) < 3f;
        }

        if (Temperature > plasmaTempAbove)
            CurrentRocketType = RocketLauncher.RocketType.Plasma;
        else if (Temperature <= cryoTempBelow)
            CurrentRocketType = RocketLauncher.RocketType.Cryo;
        else
            CurrentRocketType = RocketLauncher.RocketType.Normal;

        RocketLauncher.currentType = CurrentRocketType;

        ShadowRageActive = Light > darkThreshold;
        RoomTooBright    = (Light < brightThreshold) && !ShadowRageActive;

        if (Time.frameCount % 60 == 0)
            Debug.Log($"[Sensor] Connected:{IsConnected} | Temp:{Temperature:F1}°C | Light:{Light} | Rocket:{CurrentRocketType}");
    }

    void SimulateWithKeyboard()
    {
        if (Input.GetKey(KeyCode.LeftBracket))  Temperature -= 10f * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightBracket)) Temperature += 10f * Time.deltaTime;
        if (Input.GetKey(KeyCode.Quote))        Light = Mathf.Min(4095, Light + (int)(2500 * Time.deltaTime));
        if (Input.GetKey(KeyCode.Semicolon))    Light = Mathf.Max(0,    Light - (int)(2500 * Time.deltaTime));
        IsConnected = true;
    }

    void OnDestroy()         { StopListening(); }
    void OnApplicationQuit() { StopListening(); }

    void StopListening()
    {
        running = false;
        if (client != null) { client.Close(); client = null; }
        if (receiveThread != null && receiveThread.IsAlive) receiveThread.Join(200);
    }
}