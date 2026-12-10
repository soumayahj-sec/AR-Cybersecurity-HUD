from psycopg2.extras import Json
from app.database.connection import get_conn

def insert_findings(items):
    """Returns (missing_device_ids, inserted_count). Nothing is saved if a device is unknown."""
    conn = get_conn()
    try:
        with conn:
            with conn.cursor() as cur:
                ids = list({i.device_id for i in items})
                cur.execute("SELECT device_id FROM devices WHERE device_id = ANY(%s)", (ids,))
                known = {r[0] for r in cur.fetchall()}
                missing = sorted(set(ids) - known)
                if missing:
                    return missing, 0
                for i in items:
                    cur.execute(
                        "INSERT INTO findings (device_id, source, finding_type, severity, title, details) "
                        "VALUES (%s, %s, %s, %s, %s, %s)",
                        (i.device_id, i.source, i.finding_type, i.severity, i.title, Json(i.details)),
                    )
        return [], len(items)
    finally:
        conn.close()
