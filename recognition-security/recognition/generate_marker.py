import cv2
from pathlib import Path

# Select the ArUco dictionary
dictionary = cv2.aruco.getPredefinedDictionary(
    cv2.aruco.DICT_4X4_50
)

# Generate marker with ID 1
marker = cv2.aruco.generateImageMarker(
    dictionary,
    1,
    400
)

# Add a 50-pixel white margin around the marker
marker_with_border = cv2.copyMakeBorder(
    marker,
    50, 50, 50, 50,
    cv2.BORDER_CONSTANT,
    value=255
)

# Save inside recognition-security/images/
output_path = (
    Path(__file__).resolve().parents[1]
    / "images"
    / "aruco_test.png"
)

output_path.parent.mkdir(parents=True, exist_ok=True)

success = cv2.imwrite(str(output_path), marker_with_border)

if success:
    print("Marker ID 1 generated successfully!")
    print("Saved at:", output_path)
else:
    print("Error: Could not save the marker.")


