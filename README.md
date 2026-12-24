# AR Cybersecurity HUD - Mobile app runbook

The phone camera sees a device marker (ArUco). The app finds out which device it is,
asks the backend for the device data and the security findings, and shows them as a HUD.

## 1. Architecture (who runs where)

```
 PHONE (Unity app, mobile-app/)
   |
   |  (1) photo every second          POST  http://<RECOGNITION_SERVER_IP>:8001/api/recognize
   |------------------------------->  RECOGNITION SERVER
   |                                  recognition-security/recognition/recognize_api.py
   |                                  -> uses Asma's aruco_tracker.py (DICT_4X4_50)
   |  <-------------------------------  {"found": true, "device_id": "DEV001"}
   |
   |  (2) device data                 GET   http://<BACKEND_SERVER_IP>:8000/api/devices/DEV001
   |  (3) security findings           GET   http://<BACKEND_SERVER_IP>:8000/api/devices/DEV001/findings
   |------------------------------->  BACKEND SERVER  (FastAPI + PostgreSQL, Docker)
   |                                  backend/app/main.py, api/devices.py, api/findings.py
   |  <-------------------------------  JSON
   |
   |  HUD on screen: device card + findings (tap a finding to open its details)

 ASMA'S scanner (recognition-security/security/: nmap_parser.py, finding_generator.py)
   -> POST /api/findings on Hiba's server -> findings table -> shown by the app
```

The phone and both PCs must be on the SAME Wi-Fi network.

## 2. Where things are in the repository

| Folder | Owner | Content |
|---|---|---|
| `mobile-app/UnityProject/AR_Cybersecurity_Mobile` | Soumaya | Unity project (scene `AR_Main_Scene`) |
| `recognition-security/recognition/` | Asma | `aruco_tracker.py` (detector), `generate_marker.py`, `yolo_detector.py`, `recognize_api.py` (API for the phone) |
| `recognition-security/security/` | Asma | Nmap parser, findings generator, device mapping |
| `backend/` | Hiba | FastAPI server, database SQL, Docker |

Unity scripts (`mobile-app/.../Assets/Prefabs/`):
- `HUDController/DeviceHud.cs` - search box, device card, asks the backend for the device
- `Scripts/FindingsPanel.cs` - asks the backend for the findings, tap to expand
- `Scripts/ServerMarkerScanner.cs` - sends camera photos to the recognition API
- `Scripts/TapToPlace.cs` - places the AR cube
- `Scripts/QrScanner.cs` - older QR scanner, backup only (not active)

Marker pictures: generated with `generate_marker.py` (ArUco dictionary `DICT_4X4_50`,
marker 1 = DEV001, 2 = DEV002, 3 = DEV003, 4 = DEV004). Keep `marker_1.png` ... `marker_4.png`
in `recognition-security/images/` and show them full screen on a PC for the test.

## 3. The addresses to set in Unity (HUDController)

| Field | Component | Value | Meaning |
|---|---|---|---|
| Server Url | Device Hud | `http://<BACKEND_SERVER_IP>:8000` | Hiba's backend (device data and findings) |
| Recognize Url | Server Marker Scanner | `http://<RECOGNITION_SERVER_IP>:8001` | Soumaya's recognition API |
| Test Image Path | Server Marker Scanner | EMPTY for the phone | Only for testing in the Unity Editor |
| Use Sample Data | Device Hud | UNTICKED | Ticked = offline demo data |

Last known Hiba address: `192.168.3.172:8000`. IP addresses can change: check them again before every demo.
After changing an address, rebuild the APK (about 7 minutes).

## 4. Before ANY demo (in this order)

1. Everyone connects to the same Wi-Fi.
2. Hiba starts the backend. Check in a browser: `http://<BACKEND_SERVER_IP>:8000/api/devices/DEV001` shows JSON.
3. Soumaya starts the recognition API (leave the terminal open):
   ```
   cd recognition-security/recognition
   pip install fastapi uvicorn opencv-python-headless numpy python-multipart
   python -m uvicorn recognize_api:app --host 0.0.0.0 --port 8001
   ```
   Check: `http://localhost:8001/docs` opens, and uploading `marker_1.png` returns `DEV001`.
4. Find the PC address with `ipconfig` (IPv4 under Wi-Fi) and compare it with Recognize Url in Unity.
5. On the PHONE browser, open both addresses. If both load, the network is fine:
   - `http://<BACKEND_SERVER_IP>:8000/api/devices/DEV001`
   - `http://<RECOGNITION_SERVER_IP>:8001/docs`
6. Show `marker_1.png` full screen on the PC, point the phone at it.

## 5. Phone checklist (Samsung Galaxy)

Before plugging the phone into the PC:
- Developer options is on (Settings > About phone > Software information > tap Build number 7 times).
- USB debugging is on (Settings > Developer options).
- Use a USB cable that carries data (not a charge-only cable).
- After plugging in: choose "File transfer" in the USB notification and tap Allow on "Allow USB debugging?" (tick "Always allow").
- In Unity: File > Build Profiles > Refresh. The phone must appear in the device list.

Before testing the app:
- The phone is on the same Wi-Fi as the PCs (not mobile data). Turn mobile data OFF so Android does not route around the Wi-Fi.
- No VPN is active.
- Camera permission is allowed for the app (Settings > Apps > the app > Permissions > Camera).
- Battery saver is off, screen timeout is long, brightness is high.
- Unity: Player Settings > Allow downloads over HTTP = Always allowed.

## 6. Build and install

1. Open `AR_Main_Scene`. Console has no red errors.
2. Stop Play mode. Press Ctrl + S.
3. File > Build Profiles > Android > Build And Run (about 7 minutes).
4. No `Markers` reference image library in Assets (ARCore cannot use the plain ArUco markers).

## 7. If something does not work

| What you see | Cause | What to do |
|---|---|---|
| "Recognition server error" | Phone cannot reach the recognition API | Check the PC IP, same Wi-Fi, firewall allows Python on Private networks, server is running |
| "Point at a device marker" stays | Marker not read | Show the marker bigger, with a white margin, no glare, 20-30 cm |
| "Cannot get data from server" | Hiba's backend unreachable | Check Hiba's IP and that her server is running |
| "Device not registered" | Unknown device ID | The ID is not in the database |
| "Findings unavailable" | Findings route unreachable | Hiba's `/findings` route |
| "No findings" | No scan data for this device | Asma must send findings to the backend |
| Build fails in 0 seconds | Reference image library in project | Remove `Markers`, check the first red line in the Console |

Backup: type `DEV001` in the box and press Search. The HUD works without the marker.

## 8. Git branches

| Branch | Owner | Purpose |
|---|---|---|
| `main` | Team | Default branch: merged, stable version |
| `feature/mobile-ar` | Soumaya | Unity AR app: first version (merged into main) |
| `fix/qr-build` | Soumaya | Android build fixes (reference image library removed, texture settings) |
| `feature/aruco-recognition` | Soumaya | Server-side ArUco recognition (`recognize_api.py`, `ServerMarkerScanner.cs`) |
| `feature/backend-api` | Hiba | FastAPI backend and database |
| `feature/docker-tests` | Hiba | Docker setup and automated tests (merged into main) |
| `feature/recognition-security` | Asma | ArUco, YOLO, Nmap parser and findings generator |

The repository root also has `docker-compose.yml` (starts the backend and the Nmap parser/sender) and a GitHub Actions workflow that runs the tests.
