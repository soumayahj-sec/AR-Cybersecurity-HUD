
def create_recognition_finding(recognition_result):
    """
    Convert a recognition result into a backend-compatible finding.
    """

    return {
        "device_id": recognition_result["device_id"],
        "source": "recognition",
        "finding_type": "device_recognized",
        "severity": "info",
        "title": f'{recognition_result["device_type"]} recognized successfully',
        "details": {
            "marker_id": recognition_result["marker_id"],
            "confidence": recognition_result["confidence"],
            "device_type": recognition_result["device_type"]
        }
    }
