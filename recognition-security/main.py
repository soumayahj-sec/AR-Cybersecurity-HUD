
import cv2
from pathlib import Path
from security.finding_generator import create_recognition_finding

from recognition.yolo_detector import detect_devices
from recognition.aruco_tracker import detect_aruco_markers
from security.device_mapping import get_device_id


def marker_center(corners):
    """Calculate the center of an ArUco marker."""
    x = sum(point[0] for point in corners) / 4
    y = sum(point[1] for point in corners) / 4
    return x, y


def is_inside_box(point, box):
    """Check whether a marker center is inside a YOLO box."""
    x, y = point
    x1, y1, x2, y2 = box

    return x1 <= x <= x2 and y1 <= y <= y2


def recognize_devices(image_path):
    """Combine YOLO, ArUco, and device ID mapping."""

    image_path = Path(image_path)
    image = cv2.imread(str(image_path))

    if image is None:
        raise FileNotFoundError(f"Image not found: {image_path}")

    # Step 1: Detect device categories
    devices = detect_devices(image_path)

    # Step 2: Detect ArUco markers
    markers = detect_aruco_markers(image)

    recognition_results = []

    # Step 3: Associate markers with detected devices
    for marker in markers:
        marker_id = marker["marker_id"]
        device_id = get_device_id(marker_id)

        if device_id is None:
            continue

        center = marker_center(marker["corners"])

        for device in devices:
            if is_inside_box(center, device["bounding_box"]):

                recognition_results.append({
                    "device_id": device_id,
                    "device_type": device["device_type"],
                    "confidence": device["confidence"],
                    "marker_id": marker_id,
                })

                break

    return recognition_results


if __name__ == "__main__":
    image_path = (
        Path(__file__).resolve().parent
        / "images"
        / "laptop_with_marker.png"
    )

    results = recognize_devices(image_path)

    print("\n=== RECOGNITION RESULTS ===")
    if results:
        for result in results:
            print(result)

        findings = [
            create_recognition_finding(result)
            for result in results
        ]

        print("\n=== GENERATED FINDINGS ===")
        for finding in findings:
            print(finding)

    else:
        print("No registered devices recognized.")