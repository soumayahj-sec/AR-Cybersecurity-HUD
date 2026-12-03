CREATE TABLE IF NOT EXISTS devices (
    device_id       VARCHAR(20) PRIMARY KEY,
    device_type     VARCHAR(50),
    ip_address      VARCHAR(45),
    status          VARCHAR(20) DEFAULT 'unknown',
    security_status VARCHAR(20) DEFAULT 'not_monitored',
    alerts          TEXT[] DEFAULT '{}',
    last_seen       TIMESTAMPTZ
);

INSERT INTO devices VALUES
('DEV001', 'Laptop', '192.168.1.20', 'online', 'warning',
 ARRAY['Outdated software detected'], '2026-12-02T18:00:00Z')
ON CONFLICT DO NOTHING;
