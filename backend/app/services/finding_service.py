from psycopg2.extras import Json
from app.database.connection import get_conn


def insert_findings(items):
    """Returns (missing_device_ids, inserted_count). Duplicates are skipped."""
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
                inserted = 0
                for i in items:
                    d = Json(i.details)
                    cur.execute(
                        "INSERT INTO findings (device_id, source, finding_type, severity, title, details) "
                        "SELECT %s, %s, %s, %s, %s, %s::jsonb "
                        "WHERE NOT EXISTS (SELECT 1 FROM findings WHERE device_id = %s AND source = %s "
                        "AND finding_type = %s AND title = %s AND details = %s::jsonb)",
                        (i.device_id, i.source, i.finding_type, i.severity, i.title, d,
                         i.device_id, i.source, i.finding_type, i.title, d),
                    )
                    inserted += cur.rowcount
        return [], inserted
    finally:
        conn.close()
