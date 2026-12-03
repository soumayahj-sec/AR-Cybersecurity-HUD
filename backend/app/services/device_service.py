from psycopg2.extras import RealDictCursor
from app.database.connection import get_conn

def get_device_by_id(device_id: str):
    conn = get_conn()
    try:
        with conn.cursor(cursor_factory=RealDictCursor) as cur:
            cur.execute(
                "SELECT device_id, device_type, ip_address, status, "
                "security_status, alerts, last_seen "
                "FROM devices WHERE device_id = %s",
                (device_id,),
            )
            row = cur.fetchone()
    finally:
        conn.close()
    if row and row["last_seen"]:
        row["last_seen"] = row["last_seen"].isoformat()
    return row
