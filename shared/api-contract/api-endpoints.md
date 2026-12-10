# API Endpoints (owner: Hiba)

Base URL: http://<SERVER_IP>:8000

| Method | Path | Description |
|---|---|---|
| GET | /health | Returns {"status": "ok"} |
| GET | /api/devices/{device_id} | Returns the registered device record |
| GET | /api/devices/{device_id}/findings | Returns the list of findings (Nmap, Wazuh, recognition) for a device. 404 if the device is not registered, empty list if there are none. |
## Errors
- 404: {"detail": "Device not registered"}

## Rules
- Unavailable values use: null, "unknown", "offline" or "not_monitored". Never invented.
- Any change to this contract is announced to the team first.
