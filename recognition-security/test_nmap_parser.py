
from security.nmap_parser import parse_nmap_xml
import json

xml_file = "nmap/windows_vm.xml"

# Windows VM registered in the backend as DEV001.
findings = parse_nmap_xml(xml_file, device_id="DEV001")

print("=== NMAP FINDINGS ===")
print(json.dumps(findings, indent=4))
print(f"\nTotal findings: {len(findings)}")
