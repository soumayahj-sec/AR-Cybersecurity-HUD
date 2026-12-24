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
    public bool useSampleData = false;
    public string serverUrl = "http://172.26.193.223:8000";

    FindingsPanel findings;

    const string Green = "#3DDC84", Orange = "#FFB020", Red = "#FF5A5F", Grey = "#9AA7B8", Cyan = "#00D1FF";

    const string Sample =
        "{\"device_id\":\"DEV001\",\"device_type\":\"Laptop\",\"ip_address\":\"192.168.1.20\"," +
        "\"status\":\"online\",\"security_status\":\"warning\"," +
        "\"alerts\":[\"Outdated software detected\"],\"last_seen\":\"2026-12-02T18:00:00Z\"}";

    void Start()
    {
        findings = GetComponent<FindingsPanel>();
        Style();
        searchButton.onClick.AddListener(Search);
        idInput.onSubmit.AddListener(_ => Search());
        deviceText.text = Paint("Ready", Cyan) + "\nEnter a device ID, e.g. DEV001";
    }

    void Style()
    {
        var panel = (RectTransform)deviceText.transform.parent;
        var canvas = panel.GetComponentInParent<Canvas>();
        float topInset = (Screen.height - Screen.safeArea.yMax) / canvas.scaleFactor;

        panel.anchorMin = new Vector2(0, 1);
        panel.anchorMax = new Vector2(1, 1);
        panel.pivot = new Vector2(0.5f, 1);
        panel.anchoredPosition = new Vector2(0, -topInset);
        panel.sizeDelta = new Vector2(0, 900);
        panel.GetComponent<Image>().color = new Color32(11, 22, 38, 220);

        Place((RectTransform)idInput.transform, new Vector2(-150, -40), new Vector2(620, 110));
        Place((RectTransform)searchButton.transform, new Vector2(330, -40), new Vector2(280, 110));
        Place(deviceText.rectTransform, new Vector2(0, -190), new Vector2(940, 400));

        if (findings != null && findings.findingsText != null)
        {
            var f = findings.findingsText;
            Place(f.rectTransform, new Vector2(0, -610), new Vector2(940, 280));
            f.fontSize = 32;
            f.alignment = TextAlignmentOptions.TopLeft;
            f.color = Color.white;
            f.raycastTarget = false;
            f.richText = true;
            f.text = "";
        }

        idInput.pointSize = 44;
        if (idInput.placeholder is TMP_Text hint) hint.text = "Device ID";

        deviceText.fontSize = 36;
        deviceText.alignment = TextAlignmentOptions.TopLeft;
        deviceText.color = Color.white;
        deviceText.lineSpacing = 10;

        var toggle = Instantiate(searchButton, panel.parent);
        var rect = (RectTransform)toggle.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-40, 80);
        rect.sizeDelta = new Vector2(260, 110);
        var label = StyleButton(toggle, "Hide");
        toggle.onClick.AddListener(() =>
        {
            bool show = !panel.gameObject.activeSelf;
            panel.gameObject.SetActive(show);
            label.text = show ? "Hide" : "Show";
        });

        StyleButton(searchButton, "Search");
    }

    static void Place(RectTransform r, Vector2 position, Vector2 size)
    {
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1);
        r.anchoredPosition = position;
        r.sizeDelta = size;
    }

    static TMP_Text StyleButton(Button button, string text)
    {
        button.image.color = new Color32(0, 180, 216, 255);
        var label = button.GetComponentInChildren<TMP_Text>();
        label.text = text;
        label.fontSize = 44;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        return label;
    }

    public void SearchFor(string id)
    {
        idInput.text = id;
        Search();
    }

    public void Search()
    {
        string id = idInput.text.Trim().ToUpperInvariant();
        if (id.Length == 0) { deviceText.text = Paint("Please enter a device ID.", Orange); return; }

        StopAllCoroutines();
        if (findings != null && findings.findingsText != null) findings.findingsText.text = "";

        if (!useSampleData) { StartCoroutine(Fetch(id)); return; }

        if (id == "DEV001") Show(Sample, "SAMPLE DATA");
        else deviceText.text = Paint("Not in the sample data.", Orange);
    }

    IEnumerator Fetch(string id)
    {
        deviceText.text = Paint("Loading...", Cyan);
        string url = serverUrl.TrimEnd('/') + "/api/devices/" + UnityWebRequest.EscapeURL(id);

        using (var request = UnityWebRequest.Get(url))
        {
            request.timeout = 15;
            yield return request.SendWebRequest();

            if (request.responseCode == 404)
                deviceText.text = Paint("Device not registered.", Orange);
            else if (request.result != UnityWebRequest.Result.Success)
                deviceText.text = Paint("Cannot get data from server.", Red) + "\n" + request.error;
            else
            {
                Show(request.downloadHandler.text, "SERVER DATA");
                if (findings != null) findings.Load(serverUrl, id);
            }
        }
    }

    static string Row(string label, string value)
    {
        return "<color=" + Grey + ">" + label + "</color><pos=30%>" + value + "\n";
    }

    void Show(string json, string source)
    {
        DeviceInfo d;
        try { d = JsonUtility.FromJson<DeviceInfo>(json); }
        catch (ArgumentException) { deviceText.text = Paint("Invalid response from server.", Red); return; }

        string security = Value(d.security_status);
        string badge = Paint("[" + security.ToUpperInvariant().Replace('_', ' ') + "]", Pick(security));
        bool noAlerts = d.alerts == null || d.alerts.Length == 0;

        string text =
            Paint(source, Grey) + "\n" +
            "<size=58><b>" + Value(d.device_type) + "</b></size>\n" +
            "<size=38>" + Value(d.device_id) + "</size>   <size=42><b>" + badge + "</b></size>\n\n" +
            Row("Status", Paint(Value(d.status), Pick(d.status))) +
            Row("IP", Value(d.ip_address)) +
            Row("Last seen", LastSeen(d.last_seen)) +
            Row("Alerts", noAlerts ? Paint("none", Grey) : Paint(d.alerts.Length + " active", Orange));

        if (!noAlerts) text += Paint("   - " + string.Join("\n   - ", d.alerts), Orange);

        deviceText.text = text;
    }

    static string Pick(string value)
    {
        switch ((value ?? "").ToLowerInvariant())
        {
            case "online": case "ok": case "secure": case "safe": return Green;
            case "warning": return Orange;
            case "offline": case "critical": case "danger": return Red;
            default: return Grey;
        }
    }

    static string Paint(string text, string hex) => "<color=" + hex + ">" + text + "</color>";

    static string Value(string s) => string.IsNullOrEmpty(s) ? "unknown" : s;

    static string LastSeen(string s)
    {
        if (!DateTimeOffset.TryParse(s, out var time)) return "unknown";
        bool old = DateTimeOffset.UtcNow - time > TimeSpan.FromHours(24);
        return time.UtcDateTime.ToString("yyyy-MM-dd HH:mm") + " UTC" + (old ? " (STALE)" : "");
    }
}