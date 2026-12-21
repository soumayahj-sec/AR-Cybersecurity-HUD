using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

[Serializable]
public class FindingDetails
{
    public int port;
    public string protocol;
    public string service;
    public string product;
    public string version;
    public string ip_address;
    public string service_details;
}

[Serializable]
public class FindingInfo
{
    public string source;
    public string finding_type;
    public string severity;
    public string title;
    public FindingDetails details;
    public string detected_at;
}

[Serializable]
class FindingList
{
    public FindingInfo[] items;
}

public class FindingsPanel : MonoBehaviour
{
    public TMP_Text findingsText;
    public int maxShown = 20;

    FindingInfo[] lastItems;
    readonly HashSet<string> expanded = new HashSet<string>();
    readonly List<string> keys = new List<string>();

    public void Load(string baseUrl, string deviceId)
    {
        StopAllCoroutines();
        lastItems = null;
        expanded.Clear();
        StartCoroutine(Fetch(baseUrl, deviceId));
    }

    // Tap or click on a finding to open or close its details
    void Update()
    {
        if (findingsText == null || lastItems == null || !findingsText.gameObject.activeInHierarchy) return;

        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;

        var canvas = findingsText.canvas;
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;

        int link = TMP_TextUtilities.FindIntersectingLink(findingsText, pointer.position.ReadValue(), cam);
        if (link < 0) return;

        int index;
        if (!int.TryParse(findingsText.textInfo.linkInfo[link].GetLinkID(), out index)) return;
        if (index < 0 || index >= keys.Count) return;

        string key = keys[index];
        if (!expanded.Remove(key)) expanded.Add(key);
        Render(lastItems);
    }

    IEnumerator Fetch(string baseUrl, string deviceId)
    {
        findingsText.text = "<color=#00D1FF>Loading findings...</color>";
        string url = baseUrl.TrimEnd('/') + "/api/devices/" + UnityWebRequest.EscapeURL(deviceId) + "/findings";

        using (var req = UnityWebRequest.Get(url))
        {
            req.timeout = 15;
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                findingsText.text = "<color=#FFB020>Findings unavailable</color>";
                yield break;
            }

            FindingList list = null;
            bool bad = false;
            try { list = JsonUtility.FromJson<FindingList>("{\"items\":" + req.downloadHandler.text + "}"); }
            catch (ArgumentException) { bad = true; }

            if (bad) findingsText.text = "<color=#FF5A5F>Invalid findings format</color>";
            else Render(list == null ? null : list.items);
        }
    }

    void Render(FindingInfo[] items)
    {
        lastItems = items;
        keys.Clear();

        if (items == null || items.Length == 0)
        {
            findingsText.text = "<color=#9AA7B8>No findings</color>";
            return;
        }

        var groups = items
            .GroupBy(f => Key(f))
            .Select(g => new
            {
                Item = g.OrderByDescending(x => ParseTime(x.detected_at)).First(),
                Count = g.Count()
            })
            .OrderByDescending(x => Rank(x.Item.severity))
            .ThenByDescending(x => ParseTime(x.Item.detected_at))
            .ToList();

        var sb = new StringBuilder();

        // Summary line with a count per severity
        string summary = "";
        foreach (string level in new[] { "critical", "high", "medium", "low", "info" })
        {
            int n = groups.Count(x => (x.Item.severity ?? "info").ToLowerInvariant() == level);
            if (n > 0) summary += "<color=" + SeverityColor(level) + ">" + n + " " + level + "</color>   ";
        }
        sb.AppendLine("<b>Findings (" + groups.Count + ")</b>   " + summary);
        sb.AppendLine("<size=60%><color=#9AA7B8>Tap a finding for details</color></size>");

        var shown = groups.Take(maxShown).ToList();
        for (int i = 0; i < shown.Count; i++)
        {
            var f = shown[i].Item;
            string key = Key(f);
            keys.Add(key);
            bool open = expanded.Contains(key);
            string sev = (f.severity ?? "info").ToUpperInvariant();

            sb.AppendLine("<link=\"" + i + "\"><color=" + SeverityColor(f.severity) + ">[" + sev + "]</color> " + f.title +
                          "</link> <color=#9AA7B8>" + (open ? "[-]" : "[+]") + "</color>");

            if (open)
            {
                string tech = Technical(f);
                if (tech.Length > 0) sb.AppendLine("     <size=80%>" + tech + "</size>");

                string repeat = shown[i].Count > 1 ? "  x" + shown[i].Count + " scans" : "";
                sb.AppendLine("     <size=70%><color=#9AA7B8>" + f.source + " / " + f.finding_type + "  " + When(f.detected_at) + repeat + "</color></size>");
            }
        }

        if (groups.Count > maxShown)
        {
            sb.AppendLine("<size=70%><color=#9AA7B8>+" + (groups.Count - maxShown) + " more</color></size>");
        }

        findingsText.text = sb.ToString();
    }

    static string Key(FindingInfo f)
    {
        return (f.source ?? "") + "|" + (f.finding_type ?? "") + "|" + (f.title ?? "") + "|" + Port(f);
    }

    static string Technical(FindingInfo f)
    {
        var d = f.details;
        if (d == null) return "";

        var parts = new List<string>();
        if (d.port > 0) parts.Add((string.IsNullOrEmpty(d.protocol) ? "port" : d.protocol) + "/" + d.port);
        if (!string.IsNullOrEmpty(d.service)) parts.Add(d.service);

        if (!string.IsNullOrEmpty(d.service_details)) parts.Add(d.service_details);
        else if (!string.IsNullOrEmpty(d.product)) parts.Add((d.product + " " + d.version).Trim());

        return string.Join(" · ", parts);
    }

    static int Port(FindingInfo f)
    {
        return f.details != null ? f.details.port : 0;
    }

    static DateTimeOffset ParseTime(string s)
    {
        DateTimeOffset t;
        return DateTimeOffset.TryParse(s, out t) ? t : DateTimeOffset.MinValue;
    }

    static string When(string s)
    {
        DateTimeOffset t;
        if (!DateTimeOffset.TryParse(s, out t)) return "";
        return "last seen " + t.UtcDateTime.ToString("MM-dd HH:mm") + " UTC";
    }

    static int Rank(string s)
    {
        switch ((s ?? "").ToLowerInvariant())
        {
            case "critical": return 4;
            case "high": return 3;
            case "medium": return 2;
            case "low": return 1;
            default: return 0;
        }
    }

    static string SeverityColor(string s)
    {
        switch ((s ?? "").ToLowerInvariant())
        {
            case "critical":
            case "high": return "#FF5A5F";
            case "medium": return "#FFB020";
            case "low": return "#FFEE58";
            default: return "#90CAF9";
        }
    }
}