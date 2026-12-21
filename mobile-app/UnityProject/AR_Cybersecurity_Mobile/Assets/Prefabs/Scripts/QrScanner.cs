using System.Text.RegularExpressions;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ZXing;

public class QrScanner : MonoBehaviour
{
    public float scanInterval = 0.4f;
    public float repeatDelay = 4f;

    ARCameraManager cam;
    DeviceHud hud;
    BarcodeReaderGeneric reader;
    byte[] buffer;
    float nextScan, lastTime;
    string lastCode;
    string message = "Starting scanner...";
    static readonly Regex ValidId = new Regex("^[A-Za-z0-9_-]{1,32}$");

    void Start()
    {
        cam = FindFirstObjectByType<ARCameraManager>();
        hud = FindFirstObjectByType<DeviceHud>();
        reader = new BarcodeReaderGeneric { AutoRotate = true };
        reader.Options.TryHarder = true;
        reader.Options.PossibleFormats = new[] { BarcodeFormat.QR_CODE };
    }

    void Update()
    {
        if (Time.time < nextScan) return;
        nextScan = Time.time + scanInterval;

        if (cam == null || hud == null) { message = "Scanner setup problem"; return; }
        if (!cam.TryAcquireLatestCpuImage(out XRCpuImage image)) { message = "No camera image"; return; }

        string text;
        try { text = Decode(image); }
        finally { image.Dispose(); }

        if (string.IsNullOrEmpty(text))
        {
            if (lastCode == null || Time.time - lastTime > repeatDelay) message = "Point at a device QR code";
            return;
        }

        text = text.Trim().ToUpperInvariant();
        if (!ValidId.IsMatch(text)) { message = "This QR is not a device ID"; return; }
        if (text == lastCode && Time.time - lastTime < repeatDelay) return;

        lastCode = text;
        lastTime = Time.time;
        message = text + " detected";
        Handheld.Vibrate();
        hud.SearchFor(text);
    }

    string Decode(XRCpuImage image)
    {
        var plane = image.GetPlane(0);
        int w = image.width, h = image.height, stride = plane.rowStride;
        if (buffer == null || buffer.Length != w * h) buffer = new byte[w * h];
        NativeArray<byte> data = plane.data;
        for (int y = 0; y < h; y++) NativeArray<byte>.Copy(data, y * stride, buffer, y * w, w);
        var source = new RGBLuminanceSource(buffer, w, h, RGBLuminanceSource.BitmapFormat.Gray8);
        return reader.Decode(source)?.Text;
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box) { fontSize = Screen.width / 22, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(20, Screen.height * 0.78f, Screen.width - 40, Screen.width / 10), message, style);
    }
}
