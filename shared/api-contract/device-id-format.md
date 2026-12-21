- Currently registered: DEV001 to DEV006 (DEV006 = Windows VM, 192.168.107.103). Ask Hiba before using a new ID.# Device ID format (owner: Hiba)

- Format: `DEV` + 3 digits, e.g. `DEV001`, `DEV042` (regex: `^DEV[0-9]{3}$`).
- The server is the source of truth: only IDs registered in the `devices` table are accepted.
- ArUco/QR mapping: marker ID N maps to `f"DEV{N:03d}"` (marker 1 -> DEV001).
- Currently registered: DEV001 to DEV005. Ask Hiba before using a new ID, so it gets registered.
- Currently registered: DEV001 to DEV005. DEV001 = real Windows VM (192.168.107.103); DEV002 to DEV005 are test records.
