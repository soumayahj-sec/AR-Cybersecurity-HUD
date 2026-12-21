"""Fake backend for testing Unity. TEST DATA ONLY.  Run: python mock_server.py"""
import json
from http.server import BaseHTTPRequestHandler, HTTPServer

DEVICES = {
    "DEV001": {
        "device_id": "DEV001", "device_type": "Laptop", "ip_address": "192.168.1.20",
        "status": "online", "security_status": "warning",
        "alerts": ["Outdated software detected"], "last_seen": "2026-12-02T18:00:00Z",
    },
    "DEV002": {
        "device_id": "DEV002", "device_type": "Printer", "ip_address": None,
        "status": "offline", "security_status": "not_monitored",
        "alerts": [], "last_seen": None,
    },
}


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        prefix = "/api/devices/"
        device = DEVICES.get(self.path[len(prefix):]) if self.path.startswith(prefix) else None
        body = json.dumps(device or {"detail": "Device not found"}).encode()
        self.send_response(200 if device else 404)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)


print("Mock server on port 8000. Press Ctrl+C to stop.")
HTTPServer(("0.0.0.0", 8000), Handler).serve_forever()

