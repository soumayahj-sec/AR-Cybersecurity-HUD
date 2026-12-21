using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MarkerScanner : MonoBehaviour
{
    ARTrackedImageManager manager;
    DeviceHud hud;
    string lastId;

    void Start()
    {
        manager = GetComponent<ARTrackedImageManager>();
        hud = FindFirstObjectByType<DeviceHud>();
    }

    void Update()
    {
        foreach (var image in manager.trackables)
        {
            string id = image.referenceImage.name;
            if (image.trackingState != TrackingState.Tracking || id == lastId) continue;

            lastId = id;
            Handheld.Vibrate();
            hud.SearchFor(id);
        }
    }
}
