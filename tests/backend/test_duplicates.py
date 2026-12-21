import os
import requests

BASE = os.getenv("API_URL", "http://localhost:8000")
HEADERS = {"X-API-Key": os.getenv("API_KEY", "")}


def test_same_finding_twice_is_stored_once():
    f = [{"device_id": "DEV002", "source": "nmap", "finding_type": "dup_test",
          "severity": "info", "title": "Duplicate check", "details": {"n": 1}}]
    requests.post(f"{BASE}/api/findings", json=f, headers=HEADERS)
    r = requests.post(f"{BASE}/api/findings", json=f, headers=HEADERS)
    assert r.status_code == 201
    assert r.json()["inserted"] == 0
