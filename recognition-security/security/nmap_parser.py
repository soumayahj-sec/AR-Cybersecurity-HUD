
import xml.etree.ElementTree as ET


def parse_nmap_xml(xml_file, device_id):
    """
    Parse an Nmap XML report and generate structured findings.
    """

    tree = ET.parse(xml_file)
    root = tree.getroot()

    findings = []

    for host in root.findall("host"):

        address = host.find("address")
        target_ip = address.get("addr") if address is not None else None

        ports = host.find("ports")

        if ports is None:
            continue

        for port in ports.findall("port"):

            state = port.find("state")

            if state is None or state.get("state") != "open":
                continue

            service = port.find("service")

            port_number = int(port.get("portid"))
            protocol = port.get("protocol")

            service_name = service.get("name", "unknown") if service is not None else "unknown"
            product = service.get("product", "") if service is not None else ""
            version = service.get("version", "") if service is not None else ""

            service_details = " ".join(
                value for value in [product, version] if value
            )

            findings.append({
                "device_id": device_id,
                "source": "nmap",
                "finding_type": "service_discovered",
                "severity": "info",
                "title": f"{service_name.upper()} service discovered on port {port_number}",
                "details": {
                    "ip_address": target_ip,
                    "port": port_number,
                    "protocol": protocol,
                    "service": service_name,
                    "product": product,
                    "version": version,
                    "service_details": service_details
                }
            })

    return findings
