"""Recognition API for the mobile app: a photo comes in, a device ID goes out.
Uses Asma's ArUco detector (aruco_tracker.py) in the same folder."""
import cv2
import numpy as np
from fastapi import FastAPI, File, HTTPException, UploadFile

from aruco_tracker import detect_aruco_markers

app = FastAPI(title="Marker recognition")

# marker number -> device ID (must match Asma's device_mapping.py)
MARKER_TO_DEVICE = {1: "DEV001", 2: "DEV002", 3: "DEV003", 4: "DEV004"}


@app.post("/api/recognize")
async def recognize(image: UploadFile = File(...)):
    data = await image.read()
    frame = cv2.imdecode(np.frombuffer(data, np.uint8), cv2.IMREAD_COLOR)
    if frame is None:
        raise HTTPException(status_code=400, detail="Invalid image")

    for marker in detect_aruco_markers(frame):
        device_id = MARKER_TO_DEVICE.get(marker["marker_id"])
        if device_id:
            return {"found": True, "marker_id": marker["marker_id"], "device_id": device_id}

    return {"found": False}