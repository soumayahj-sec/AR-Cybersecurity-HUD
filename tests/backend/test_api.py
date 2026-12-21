import os
import requests

BASE = os.getenv("API_URL", "http://localhost:8000")
KEY = os.getenv("API_KEY", "")
HEADERS = {"X-API-Key": KEY}


def test_health():
    r = requests.get(f"{BASE}/health")
    assert r.status_code == 200
    assert r.json() == {"status": "ok"}


def test_get_registered_device():
    r = requests.get(f"{BASE}/api/devices/DEV001")
    assert r.status_code == 200
    body = r.json()
    for field in ["device_id", "device_type", "ip_address", "status",
                  "security_status", "alerts", "last_seen"]:
        assert field in body
    assert body["device_id"] == "DEV001"


def test_unknown_device_returns_404():
    assert requests.get(f"{BASE}/api/devices/DEV999").status_code == 404


def test_offline_device_has_null_last_seen():
    body = requests.get(f"{BASE}/api/devices/DEV003").json()
    assert body["status"] == "offline"
    assert body["last_seen"] is None


def test_findings_for_device():
    r = requests.get(f"{BASE}/api/devices/DEV005/findings")
    assert r.status_code == 200
    assert len(r.json()) >= 2


def test_post_without_key_is_rejected():
    assert requests.post(f"{BASE}/api/findings", json=[]).status_code == 401


def test_post_invalid_severity_is_rejected():
    bad = [{"device_id": "DEV002", "source": "nmap", "finding_type": "open_port",
            "severity": "huge", "title": "x"}]
    r = requests.post(f"{BASE}/api/findings", json=bad, headers=HEADERS)
    assert r.status_code == 422


def test_post_unknown_device_is_rejected():
    bad = [{"device_id": "DEV999", "source": "nmap", "finding_type": "open_port",
            "title": "x"}]
    r = requests.post(f"{BASE}/api/findings", json=bad, headers=HEADERS)
    assert r.status_code == 404
