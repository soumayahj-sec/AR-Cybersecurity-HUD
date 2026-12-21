
import cv2


# 1. Select the ArUco dictionary
aruco_dictionary = cv2.aruco.getPredefinedDictionary(
    cv2.aruco.DICT_4X4_50
)

# 2. Configure the detector
parameters = cv2.aruco.DetectorParameters()

detector = cv2.aruco.ArucoDetector(
    aruco_dictionary,
    parameters
)


def detect_aruco_markers(image):
    """
    Detect ArUco markers in an image.

    Returns:
        A list containing marker IDs and their corners.
    """

    corners, ids, rejected = detector.detectMarkers(image)

    detected_markers = []

    if ids is not None:
        for marker_corners, marker_id in zip(corners, ids.flatten()):

            detected_markers.append({
                "marker_id": int(marker_id),
                "corners": marker_corners[0].tolist()
            })

    return detected_markers


if __name__ == "__main__":

    image = cv2.imread("images/aruco_test.jpg")

    if image is None:
        raise FileNotFoundError(
            "Please add an image named aruco_test.jpg inside images/"
        )

    markers = detect_aruco_markers(image)

    if markers:
        cv2.aruco.drawDetectedMarkers(
            image,
            [
                # Reconstruct the corner array expected by OpenCV
                __import__("numpy").array(m["corners"], dtype="float32").reshape(1, 4, 2)
                for m in markers
            ],
            __import__("numpy").array(
                [[m["marker_id"]] for m in markers],
                dtype="int32"
            )
        )

        for marker in markers:
            print("Detected marker ID:", marker["marker_id"])

    else:
        print("No ArUco markers detected.")

    cv2.imshow("ArUco Detection", image)
    cv2.waitKey(0)
    cv2.destroyAllWindows()
