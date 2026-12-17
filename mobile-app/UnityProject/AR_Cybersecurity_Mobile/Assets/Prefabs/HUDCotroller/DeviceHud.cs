using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

[Serializable]
public class DeviceInfo
{
    public string device_id;
    public string device_type;
    public string ip_address;
    public string status;
    public string security_status;
    public string[] alerts;
    public string last_seen;
}

public class DeviceHud : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField idInput;
    public Button searchButton;
    public TMP_Text deviceText;

    [Header("Backend")]
    public bool useSampleData = true;
    public string serverUrl = "http://localhost:8000";

    const string Sample =
        "{\"device_id\":\"DEV001\",\"device_type\":\"Laptop\",\"ip_address\":\"192.168.1.20\"," +
        "\"status\":\"online\",\"security_status\":\"warning\"," +
        "\"alerts\":[\"Outdated software detected\"],\"last_seen\":\"2026-12-02T18:00:00Z\"}";

    void Start()
    {
        searchButton.onClick.AddListener(Search);
        deviceText.text = "Enter a device ID, e.g. DEV001";
    }

    public void Search()
    {
        string id = idInput.text.Trim().ToUpperInvariant();
        if (id.Length == 0) { deviceText.text = "Please enter a device ID."; return; }

        StopAllCoroutines();

        if (!useSampleData) { StartCoroutine(Fetch(id)); return; }

        if (id == "DEV001") Show(Sample, "SAMPLE DATA");
        else deviceText.text = id + " is not in the sample data.";
    }

    IEnumerator Fetch(string id)
    {
        deviceText.text = "Loading " + id + "...";
        string url = serverUrl.TrimEnd('/') + "/api/devices/" + UnityWebRequest.EscapeURL(id);

        using (var request = UnityWebRequest.Get(url))
        {
            request.timeout = 8;
            yield return request.SendWebRequest();

            if (request.responseCode == 404)
                deviceText.text = id + " is not registered.";
            else if (request.result != UnityWebRequest.Result.Success)
                deviceText.text = "Cannot get data from server.\n" + request.error;
            else
                Show(request.downloadHandler.text, "SERVER DATA");
        }
    }

    void Show(string json, string source)
    {
        DeviceInfo d;
        try { d = JsonUtility.FromJson<DeviceInfo>(json); }
        catch (ArgumentException) { deviceText.text = "Invalid response from server."; return; }

        string alerts = d.alerts == null || d.alerts.Length == 0
            ? "none received"
            : string.Join(", ", d.alerts);

        deviceText.text =
            "[" + source + "]\n" +
            "Device: " + Value(d.device_id) + "\n" +
            "Type: " + Value(d.device_type) + "\n" +
            "IP: " + Value(d.ip_address) + "\n" +
            "Status: " + Value(d.status) + "\n" +
            "Security: " + Value(d.security_status) + "\n" +
            "Alerts: " + alerts + "\n" +
            "Last seen: " + LastSeen(d.last_seen);
    }

    static string Value(string s) => string.IsNullOrEmpty(s) ? "unknown" : s;

    static string LastSeen(string s)
    {
        if (!DateTimeOffset.TryParse(s, out var time)) return "unknown";
        bool old = DateTimeOffset.UtcNow - time > TimeSpan.FromHours(24);
        return time.UtcDateTime.ToString("yyyy-MM-dd HH:mm") + " UTC" + (old ? " (STALE)" : "");
    }
}
