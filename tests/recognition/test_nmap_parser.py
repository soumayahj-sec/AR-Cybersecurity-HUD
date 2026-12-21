from pathlib import Path
import re
from app.schemas.finding import FindingCreate
from security.nmap_parser import parse_nmap_xml

XML = Path("/recognition-security/nmap/windows_vm.xml")


def test_open_port_5357_is_found():
    findings = parse_nmap_xml(XML, "DEV006")
    assert len(findings) == 1
    d = findings[0]["details"]
    assert d["port"] == 5357
    assert d["protocol"] == "tcp"
    assert d["service"] == "http"
    assert d["ip_address"] == "192.168.107.103"


def test_filtered_ports_are_ignored():
    ports = {f["details"]["port"] for f in parse_nmap_xml(XML, "DEV006")}
    assert ports == {5357}


def test_findings_are_valid_for_the_api_schema():
    for f in parse_nmap_xml(XML, "DEV006"):
        assert f["source"] == "nmap"
        FindingCreate(**f)


def test_device_id_follows_registry_format():
    for f in parse_nmap_xml(XML, "DEV006"):
        assert re.fullmatch(r"DEV[0-9]{3}", f["device_id"])
