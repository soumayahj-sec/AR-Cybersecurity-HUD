using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

[Serializable] public class FindingDetails { public int port; public string protocol; public string service; public string product; public string version; }
[Serializable] public class FindingInfo { public string source; public string finding_type; public string severity; public string title; public FindingDetails details; public string detected_at; }
[Serializable] class FindingList { public FindingInfo[] items; }

public class FindingsPanel : MonoBehaviour
{
    public TMP_Text findingsText;

    public void Load(string baseUrl, string deviceId)
    {
        StopAllCoroutines();
        StartCoroutine(Fetch(baseUrl, deviceId));
    }

    IEnumerator Fetch(string baseUrl, string deviceId)
    {
        findingsText.text = "Loading findings...";
        string url = baseUrl.TrimEnd('/') + "/api/devices/" + UnityWebRequest.EscapeURL(deviceId) + "/findings";
        using var req = UnityWebRequest.Get(url);
        req.timeout = 8;
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success) { findingsText.text = "Findings unavailable"; yield break; }

        var list = JsonUtility.FromJson<FindingList>("{\"items\":" + req.downloadHandler.text + "}");
        if (list == null || list.items == null || list.items.Length == 0) { findingsText.text = "No findings"; yield break; }

        var sb = new StringBuilder("<b>Findings</b>\n");
        foreach (var f in list.items)
        {
            sb.Append($"<color={Color(f.severity)}>● {f.severity?.ToUpper()}</color> {f.title}  <size=70%>({f.source})</size>\n");
            var d = f.details;
            if (d != null && d.port > 0)
            {
                sb.Append($"   <size=80%>Port {d.port}/{d.protocol} · {d.service}");
                if (!string.IsNullOrEmpty(d.product)) sb.Append($" · {d.product} {d.version}");
                sb.Append("</size>\n");
            }
        }
        findingsText.text = sb.ToString();
    }

    static string Color(string s) => s switch
    {
        "critical" or "high" => "#FF5252",
        "medium" => "#FFA726",
        "low" => "#FFEE58",
        _ => "#90CAF9"
    };
}
