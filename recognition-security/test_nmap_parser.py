
from security.nmap_parser import parse_nmap_xml
import json

xml_file = "nmap/windows_vm.xml"

# Temporary ID for testing only — not a registered device ID.
findings = parse_nmap_xml(xml_file, device_id="DEV006")

print("=== NMAP FINDINGS ===")
print(json.dumps(findings, indent=4))
print(f"\nTotal findings: {len(findings)}")
