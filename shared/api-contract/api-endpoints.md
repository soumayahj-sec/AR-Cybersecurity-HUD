# API Endpoints (owner: Hiba)

Base URL: http://<SERVER_IP>:8000

| Method | Path | Description |
|---|---|---|
| GET | /health | Returns {"status": "ok"} |
| GET | /api/devices/{device_id} | Returns the registered device record |
| GET | /api/devices/{device_id}/findings | Returns the list of findings (Nmap, Wazuh, recognition) for a device. 404 if the device is not registered, empty list if there are none. |
| POST | /api/findings | Adds a list of findings. Requires header `X-API-Key`. Body: JSON list of {device_id, source, finding_type, severity, title, details}. Returns 201 {"inserted": N}. Errors: 401 bad key, 404 unknown device, 422 invalid field. |
## Errors
- 404: {"detail": "Device not registered"}

## Rules
- Unavailable values use: null, "unknown", "offline" or "not_monitored". Never invented.
- Any change to this contract is announced to the team first.
