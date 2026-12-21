import os
import re
import psycopg2
import pytest


@pytest.fixture
def conn():
    c = psycopg2.connect(
        host=os.getenv("DB_HOST", "db"),
        dbname=os.getenv("POSTGRES_DB"),
        user=os.getenv("POSTGRES_USER"),
        password=os.getenv("POSTGRES_PASSWORD"),
    )
    yield c
    c.rollback()
    c.close()


def columns(conn, table):
    with conn.cursor() as cur:
        cur.execute(
            "SELECT column_name FROM information_schema.columns WHERE table_name = %s",
            (table,),
        )
        return {r[0] for r in cur.fetchall()}


def test_devices_columns(conn):
    expected = {"device_id", "device_type", "ip_address", "status",
                "security_status", "alerts", "last_seen"}
    assert expected <= columns(conn, "devices")


def test_findings_columns(conn):
    expected = {"id", "device_id", "source", "finding_type",
                "severity", "title", "details", "detected_at"}
    assert expected <= columns(conn, "findings")


def test_registered_devices_exist(conn):
    with conn.cursor() as cur:
        cur.execute("SELECT device_id FROM devices")
        ids = {r[0] for r in cur.fetchall()}
    assert {"DEV001", "DEV002", "DEV003", "DEV004", "DEV005", "DEV006"} <= ids


def test_all_device_ids_follow_format(conn):
    with conn.cursor() as cur:
        cur.execute("SELECT device_id FROM devices")
        for (device_id,) in cur.fetchall():
            assert re.fullmatch(r"DEV[0-9]{3}", device_id), device_id


def test_finding_for_unknown_device_is_rejected(conn):
    with conn.cursor() as cur:
        with pytest.raises(psycopg2.errors.ForeignKeyViolation):
            cur.execute(
                "INSERT INTO findings (device_id, source, finding_type, severity, title) "
                "VALUES ('DEV999', 'nmap', 'x', 'info', 'x')"
            )


def test_duplicate_device_id_is_rejected(conn):
    with conn.cursor() as cur:
        with pytest.raises(psycopg2.errors.UniqueViolation):
            cur.execute("INSERT INTO devices (device_id) VALUES ('DEV001')")
