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

INSERT INTO devices VALUES
('DEV002', 'Router',  '192.168.1.1',   'online',  'secure',        '{}', '2026-12-03T10:00:00Z'),
('DEV003', 'Printer', '192.168.1.120', 'offline', 'not_monitored', '{}', NULL),
('DEV004', 'Laptop',  NULL,            'unknown', 'not_monitored', '{}', NULL),
('DEV005', 'Laptop',  '192.168.1.30',  'online',  'critical',      ARRAY['Suspicious login attempts','Open port 3389 detected'], '2026-12-03T11:30:00Z')
ON CONFLICT DO NOTHING;
