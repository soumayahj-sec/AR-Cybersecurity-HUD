using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[System.Serializable]
class RecognizeResult
{
    public bool found;
    public int marker_id;
    public string device_id;
}

public class ServerMarkerScanner : MonoBehaviour
{
    public string recognizeUrl = "";   // empty = use the HUD's server
    public float interval = 1f;
    public int width = 640;
    public float repeatDelay = 4f;

    ARCameraManager cam;
    DeviceHud hud;
    float nextTime, lastTime;
    string lastId;
    bool busy;
    string message = "Point at a device marker";

    void Start()
    {
        cam = FindFirstObjectByType<ARCameraManager>();
        hud = GetComponent<DeviceHud>();
    }

    void Update()
    {
        if (busy || cam == null || hud == null || Time.time < nextTime) return;
        nextTime = Time.time + interval;

        if (!cam.TryAcquireLatestCpuImage(out XRCpuImage image)) return;

        int w = width;
        int h = Mathf.Max(1, image.height * width / image.width);
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);

        using (image)
        {
            var p = new XRCpuImage.ConversionParams
            {
                inputRect = new RectInt(0, 0, image.width, image.height),
                outputDimensions = new Vector2Int(w, h),
                outputFormat = TextureFormat.RGBA32,
                transformation = XRCpuImage.Transformation.MirrorY
            };
            image.Convert(p, tex.GetRawTextureData<byte>());
        }

        tex.Apply();
        byte[] jpg = tex.EncodeToJPG(75);
        Destroy(tex);
        StartCoroutine(Send(jpg));
    }

    IEnumerator Send(byte[] jpg)
    {
        busy = true;

        var form = new WWWForm();
        form.AddBinaryData("image", jpg, "frame.jpg", "image/jpeg");
        string baseUrl = string.IsNullOrEmpty(recognizeUrl) ? hud.serverUrl : recognizeUrl;
        string url = baseUrl.TrimEnd('/') + "/api/recognize";

        using (var req = UnityWebRequest.Post(url, form))
        {
            req.timeout = 10;
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                message = "Recognition server error";
            }
            else
            {
                var r = JsonUtility.FromJson<RecognizeResult>(req.downloadHandler.text);
                if (r != null && r.found && !string.IsNullOrEmpty(r.device_id))
                {
                    if (r.device_id != lastId || Time.time - lastTime > repeatDelay)
                    {
                        lastId = r.device_id;
                        message = r.device_id + " detected";
                        Handheld.Vibrate();
                        hud.SearchFor(r.device_id);
                    }
                    lastTime = Time.time;
                }
                else if (Time.time - lastTime > repeatDelay)
                {
                    lastId = null;
                    message = "Point at a device marker";
                }
            }
        }

        busy = false;
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box) { fontSize = Screen.width / 22, alignment = TextAlignmentOptions_Fix() };
        GUI.Box(new Rect(20, Screen.height * 0.78f, Screen.width - 40, Screen.width / 10), message, style);
    }

    static TextAnchor TextAlignmentOptions_Fix() { return TextAnchor.MiddleCenter; }
}