using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Put this on the XR Origin object.
[RequireComponent(typeof(ARRaycastManager))]
public class TapToPlace : MonoBehaviour
{
    public GameObject cubePrefab;

    ARRaycastManager raycaster;
    GameObject placed;
    readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake() => raycaster = GetComponent<ARRaycastManager>();

    void Update()
    {
        // Pointer = finger on the phone, mouse in the Editor
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;

        Vector2 position = pointer.position.ReadValue();
        if (IsOverUI(position)) return;
        if (!raycaster.Raycast(position, hits, TrackableType.PlaneWithinPolygon)) return;

        Pose pose = hits[0].pose;
        Vector3 onTop = pose.position + pose.up * (cubePrefab.transform.localScale.y / 2f);

        if (placed == null) placed = Instantiate(cubePrefab, onTop, pose.rotation);
        else placed.transform.SetPositionAndRotation(onTop, pose.rotation);
    }

    static bool IsOverUI(Vector2 position)
    {
        if (EventSystem.current == null) return false;
        var data = new PointerEventData(EventSystem.current) { position = position };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        return results.Count > 0;
    }
}
