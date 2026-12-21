def get_device_id(marker_id):
    """
    Convert an ArUco marker ID into a registered device ID.
    Supports markers 1 to 4.
    """

    if not isinstance(marker_id, int) or isinstance(marker_id, bool):
        raise TypeError("marker_id must be an integer")

    if not 1 <= marker_id <= 4:
        return None

    return f"DEV{marker_id:03d}"