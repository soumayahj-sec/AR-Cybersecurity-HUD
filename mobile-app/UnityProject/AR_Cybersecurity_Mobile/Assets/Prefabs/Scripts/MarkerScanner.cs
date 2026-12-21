using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MarkerScanner : MonoBehaviour
{
    public float repeatDelay = 3f;

    ARTrackedImageManager manager;
    DeviceHud hud;
    string lastId;
    float lastTime;
    string message = "Point at a device marker";

    void Start()
    {
        manager = GetComponent<ARTrackedImageManager>();
        hud = FindFirstObjectByType<DeviceHud>();
    }

    void Update()
    {
        if (manager == null || hud == null) { message = "Scanner setup problem"; return; }

        bool seenNow = false;
        foreach (var image in manager.trackables)
        {
            if (image.trackingState != TrackingState.Tracking) continue;
            seenNow = true;

            string id = image.referenceImage.name;
            if (id == lastId && Time.time - lastTime < repeatDelay) { lastTime = Time.time; break; }

            lastId = id;
            lastTime = Time.time;
            message = id + " detected";
            Handheld.Vibrate();
            hud.SearchFor(id);
            break; // handle one marker at a time
        }

        // Marker gone for a while: allow scanning it again
        if (!seenNow && Time.time - lastTime > repeatDelay)
        {
            lastId = null;
            message = "Point at a device marker";
        }
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box) { fontSize = Screen.width / 22, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(20, Screen.height * 0.78f, Screen.width - 40, Screen.width / 10), message, style);
    }
}
