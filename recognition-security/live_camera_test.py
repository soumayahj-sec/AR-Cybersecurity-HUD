
import cv2

from recognition.yolo_detector import model, DEVICE_CLASSES
from recognition.aruco_tracker import detect_aruco_markers
from security.device_mapping import get_device_id
from security.finding_generator import create_recognition_finding


def marker_center(corners):
    x = sum(point[0] for point in corners) / 4
    y = sum(point[1] for point in corners) / 4
    return x, y


def is_inside_box(point, box):
    x, y = point
    x1, y1, x2, y2 = box
    return x1 <= x <= x2 and y1 <= y <= y2


cap = cv2.VideoCapture(0)

if not cap.isOpened():
    raise RuntimeError("Cannot access the camera.")

reported_devices = set()

print("Live recognition started. Press Q to quit.")

try:
    while True:
        success, frame = cap.read()

        if not success:
            print("Cannot read camera frame.")
            break

        # Detect devices using YOLO
        yolo_results = model(frame, conf=0.25, verbose=False)

        devices = []

        for result in yolo_results:
            for box in result.boxes:
                class_name = model.names[int(box.cls[0])]

                if class_name in DEVICE_CLASSES:
                    devices.append({
                        "device_type": DEVICE_CLASSES[class_name],
                        "confidence": round(float(box.conf[0]), 3),
                        "bounding_box": box.xyxy[0].tolist()
                    })

        # Detect ArUco markers
        markers = detect_aruco_markers(frame)

        # Associate markers with detected devices
        for marker in markers:
            marker_id = marker["marker_id"]
            device_id = get_device_id(marker_id)

            if device_id is None:
                continue

            center = marker_center(marker["corners"])

            for device in devices:
                box = device["bounding_box"]

                if is_inside_box(center, box):
                    x1, y1, x2, y2 = map(int, box)

                    cv2.rectangle(
                        frame, (x1, y1), (x2, y2), (0, 255, 0), 2
                    )

                    label = f'{device_id} - {device["device_type"]}'

                    cv2.putText(
                        frame, label, (x1, y1 - 10),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.6,
                        (0, 255, 0), 2
                    )

                    # Generate each finding only once per session
                    if device_id not in reported_devices:
                        recognition = {
                            "device_id": device_id,
                            "device_type": device["device_type"],
                            "confidence": device["confidence"],
                            "marker_id": marker_id
                        }

                        finding = create_recognition_finding(recognition)

                        print("\n=== LIVE RECOGNITION ===")
                        print(recognition)
                        print("\n=== GENERATED FINDING ===")
                        print(finding)

                        reported_devices.add(device_id)

                    break

        cv2.imshow("Live Device Recognition", frame)

        if cv2.waitKey(1) & 0xFF == ord("q"):
            break

finally:
    cap.release()
    cv2.destroyAllWindows()
    print("Live recognition stopped.")
