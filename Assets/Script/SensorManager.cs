using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

/// <summary>
/// Menerima data sensor dari ESP32 (UDP) dan menerjemahkannya menjadi state game:
///  - Tipe roket berdasarkan suhu (DHT11)
///  - Shadow Rage / Room Too Bright berdasarkan cahaya (LDR)
/// Letakkan SATU script ini di sebuah GameObject kosong bernama "SensorManager" di scene gameplay.
///
/// CATATAN: LDR pada rangkaian ini TERBALIK — nilai TINGGI = gelap, nilai RENDAH = terang.
/// Logika cahaya di bawah sudah disesuaikan untuk itu.
/// </summary>
public class SensorManager : MonoBehaviour
{
    public static SensorManager Instance { get; private set; }

    [Header("Network")]
    public int listenPort = 8888;          // HARUS sama dengan UDP_PORT di ESP32

    [Header("Threshold Suhu (DHT11) — °C")]
    public float plasmaTempAbove = 28f;    // suhu > 28  → Plasma
    public float cryoTempBelow   = 24f;    // suhu <= 24 → Cryo  (di antaranya → Normal)

    [Header("Threshold Cahaya (LDR) — nilai mentah 0..4095")]
    [Tooltip("Nilai light DI ATAS ini dianggap GELAP → Shadow Rage (LDR terbalik)")]
    public int darkThreshold = 3500;
    [Tooltip("Nilai light DI BAWAH ini dianggap TERANG → health drain (LDR terbalik)")]
    public int brightThreshold = 2900;

    [Header("Debug / Tes tanpa ESP32")]
    [Tooltip("Centang untuk simulasi pakai keyboard: [ ] suhu, ; ' cahaya")]
    public bool useKeyboardSimulation = false;

    // ---- Nilai sensor terkini (hanya dibaca dari main thread) ----
    public float Temperature { get; private set; } = 25f;
    public float Humidity    { get; private set; } = 50f;
    public int   Light       { get; private set; } = 1500;
    public bool  IsConnected { get; private set; }

    // ---- State turunan yang dipakai script lain ----
    public bool ShadowRageActive { get; private set; }
    public bool RoomTooBright    { get; private set; }
    public RocketLauncher.RocketType CurrentRocketType { get; private set; }

    // ---- Internal threading ----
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
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        StartListening();
    }

    void StartListening()
    {
        try
        {
            client = new UdpClient();
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.Bind(new IPEndPoint(IPAddress.Any, listenPort));
            running = true;
            receiveThread = new Thread(ReceiveLoop) { IsBackground = true };
            receiveThread.Start();
            Debug.Log("[SensorManager] Mendengarkan UDP di port " + listenPort);
        }
        catch (Exception e)
        {
            Debug.LogError("[SensorManager] Gagal membuka socket: " + e.Message);
        }
    }

    void ReceiveLoop()
    {
        IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
        while (running)
        {
            try
            {
                byte[] data = client.Receive(ref remote);          // blocking
                string json = System.Text.Encoding.UTF8.GetString(data);
                SensorPacket p = JsonUtility.FromJson<SensorPacket>(json);
                if (p != null)
                {
                    lock (dataLock)
                    {
                        rawTemp = p.temp;
                        rawLight = p.light;
                        rawHum = p.hum;
                        gotNewData = true;
                    }
                }
            }
            catch (Exception) { /* socket ditutup atau paket rusak — abaikan */ }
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
                    fresh = true;
                }
            }
            if (fresh) lastPacketTime = Time.realtimeSinceStartup;
            IsConnected = (Time.realtimeSinceStartup - lastPacketTime) < 3f;
        }

        // ---- Tentukan tipe roket dari suhu ----
        if (Temperature > plasmaTempAbove)
            CurrentRocketType = RocketLauncher.RocketType.Plasma;
        else if (Temperature <= cryoTempBelow)
            CurrentRocketType = RocketLauncher.RocketType.Cryo;
        else
            CurrentRocketType = RocketLauncher.RocketType.Normal;

        // RocketLauncher membaca static ini saat menembak — tidak perlu mengedit RocketLauncher
        RocketLauncher.currentType = CurrentRocketType;

        // ---- Tentukan kondisi cahaya (LDR TERBALIK: gelap = nilai TINGGI) ----
        ShadowRageActive = Light > darkThreshold;
        RoomTooBright    = (Light < brightThreshold) && !ShadowRageActive;
    }

    void SimulateWithKeyboard()
    {
        if (Input.GetKey(KeyCode.LeftBracket))  Temperature -= 10f * Time.deltaTime; // [ dinginkan
        if (Input.GetKey(KeyCode.RightBracket)) Temperature += 10f * Time.deltaTime; // ] panaskan
        // Catatan: simulasi cahaya juga mengikuti LDR terbalik (tahan ' untuk menggelapkan = naik)
        if (Input.GetKey(KeyCode.Quote))        Light = Mathf.Min(4095, Light + (int)(2500 * Time.deltaTime)); // ' gelapkan (naik)
        if (Input.GetKey(KeyCode.Semicolon))    Light = Mathf.Max(0,    Light - (int)(2500 * Time.deltaTime)); // ; terangkan (turun)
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
