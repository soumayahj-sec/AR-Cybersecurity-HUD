import argparse
import os
import sys
import requests
from security.nmap_parser import parse_nmap_xml

parser = argparse.ArgumentParser()
parser.add_argument("xml_file")
parser.add_argument("device_id")
parser.add_argument("--dry-run", action="store_true")
args = parser.parse_args()

findings = parse_nmap_xml(args.xml_file, args.device_id)
print(f"{len(findings)} finding(s) parsed for {args.device_id}")

if args.dry_run:
    for f in findings:
        print(" -", f["title"])
    sys.exit(0)

api_url = os.getenv("API_URL", "http://api:8000")
api_key = os.getenv("API_KEY", "")
if not api_key:
    sys.exit("API_KEY is not set")

r = requests.post(
    f"{api_url}/api/findings",
    json=findings,
    headers={"X-API-Key": api_key},
    timeout=10,
)
print(r.status_code, r.text)
sys.exit(0 if r.ok else 1)
