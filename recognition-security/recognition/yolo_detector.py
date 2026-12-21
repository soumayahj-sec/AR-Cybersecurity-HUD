from ultralytics import YOLO
from pathlib import Path


# Locate the YOLO model
MODEL_PATH = (
    Path(__file__).resolve().parents[1]
    / "yolov8n.pt"
)

# Load the model once
model = YOLO(str(MODEL_PATH))


# Categories relevant to our project
DEVICE_CLASSES = {
    "laptop": "Laptop",
    "router": "Router",
    "printer": "Printer",
    "cell phone": "Phone",
}


def detect_devices(image_path, confidence_threshold=0.25):
    """
    Detect device categories in an image.

    Returns a list of detected devices with their
    category, confidence, and bounding box.
    """

    results = model(
        str(image_path),
        conf=confidence_threshold,
        verbose=False
    )

    detected_devices = []

    for result in results:
        for box in result.boxes:

            class_name = model.names[int(box.cls[0])]

            if class_name in DEVICE_CLASSES:

                detected_devices.append({
                    "device_type": DEVICE_CLASSES[class_name],
                    "confidence": round(float(box.conf[0]), 3),
                    "bounding_box": box.xyxy[0].tolist()
                })

    return detected_devices
