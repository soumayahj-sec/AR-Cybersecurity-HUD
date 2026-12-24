
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[System.Serializable]
public class RecognizeResult
{
    public bool found;
    public int marker_id;
    public string device_id;
}

public class ServerMarkerScanner : MonoBehaviour
{
    [Header("Recognition Server")]
    public string recognizeUrl = "http://172.26.193.7:8001";

    [Header("Camera Settings")]
    public float interval = 0.5f;
    public int width = 640;
    public int jpegQuality = 80;

    [Header("Detection Settings")]
    public float repeatDelay = 4f;

    private ARCameraManager cam;
    private DeviceHud hud;

    private float nextTime;
    private float lastTime;
    private string lastId;
    private bool busy;

    private string message = "Starting camera...";

    void Start()
    {
        cam = FindFirstObjectByType<ARCameraManager>();
        hud = FindFirstObjectByType<DeviceHud>();

        if (cam == null)
        {
            message = "ERROR: AR Camera Manager not found";
            Debug.LogError(message);
            return;
        }

        if (hud == null)
        {
            message = "ERROR: DeviceHud not found";
            Debug.LogError(message);
            return;
        }

        message = "Camera ready - point at a marker";
        Debug.Log("Recognition URL: " + recognizeUrl);
    }

    void Update()
    {
        if (busy || cam == null || hud == null)
            return;

        if (Time.time < nextTime)
            return;

        nextTime = Time.time + interval;

        if (!cam.TryAcquireLatestCpuImage(out XRCpuImage image))
        {
            Debug.LogWarning("Could not acquire camera image");
            return;
        }

        int w = width;
        int h = Mathf.Max(1, image.height * width / image.width);

        Texture2D tex = new Texture2D(
            w, h, TextureFormat.RGBA32, false
        );

        try
        {
            var conversion = new XRCpuImage.ConversionParams
            {
                inputRect = new RectInt(
                    0, 0, image.width, image.height
                ),
                outputDimensions = new Vector2Int(w, h),
                outputFormat = TextureFormat.RGBA32,
                transformation = XRCpuImage.Transformation.None
            };

            image.Convert(
                conversion,
                tex.GetRawTextureData<byte>()
            );

            tex.Apply();

            byte[] jpg = tex.EncodeToJPG(jpegQuality);

            Debug.Log("Camera frame captured: " + jpg.Length + " bytes");

            StartCoroutine(Send(jpg));
        }
        catch (System.Exception e)
        {
            message = "Camera conversion error";
            Debug.LogError(e);
        }
        finally
        {
            image.Dispose();
            Destroy(tex);
        }
    }

    IEnumerator Send(byte[] jpg)
    {
        busy = true;

        string url = recognizeUrl.TrimEnd('/') + "/api/recognize";

        WWWForm form = new WWWForm();
        form.AddBinaryData(
            "image",
            jpg,
            "frame.jpg",
            "image/jpeg"
        );

        Debug.Log("Sending image to: " + url);

        using (UnityWebRequest req = UnityWebRequest.Post(url, form))
        {
            req.timeout = 10;

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                message = "Recognition server error";
                Debug.LogError(
                    "Recognition error: " + req.error +
                    " | Response: " + req.downloadHandler.text
                );
            }
            else
            {
                string response = req.downloadHandler.text;
                Debug.Log("Recognition response: " + response);

                RecognizeResult r =
                    JsonUtility.FromJson<RecognizeResult>(response);

                if (r != null && r.found &&
                    !string.IsNullOrEmpty(r.device_id))
                {
                    message = "Detected: " + r.device_id;

                    if (r.device_id != lastId ||
                        Time.time - lastTime > repeatDelay)
                    {
                        lastId = r.device_id;
                        Handheld.Vibrate();
                        hud.SearchFor(r.device_id);

                        Debug.Log("Device identified: " + r.device_id);
                    }

                    lastTime = Time.time;
                }
                else
                {
                    if (Time.time - lastTime > repeatDelay)
                    {
                        message = "No marker detected - point at marker";
                        lastId = null;
                    }
                }
            }
        }

        busy = false;
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = Mathf.Max(16, Screen.width / 25);
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;

        GUI.Box(
            new Rect(
                20,
                Screen.height * 0.78f,
                Screen.width - 40,
                Screen.width / 10
            ),
            message,
            style
        );
    }
}
