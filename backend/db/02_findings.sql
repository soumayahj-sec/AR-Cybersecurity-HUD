CREATE TABLE IF NOT EXISTS findings (
    id            SERIAL PRIMARY KEY,
    device_id     VARCHAR(20) NOT NULL REFERENCES devices(device_id) ON DELETE CASCADE,
    source        VARCHAR(20) NOT NULL,
    finding_type  VARCHAR(30) NOT NULL,
    severity      VARCHAR(20) NOT NULL DEFAULT 'info',
    title         TEXT NOT NULL,
    details       JSONB DEFAULT '{}',
    detected_at   TIMESTAMPTZ DEFAULT now()
);

CREATE INDEX IF NOT EXISTS idx_findings_device ON findings(device_id);

INSERT INTO findings (device_id, source, finding_type, severity, title, details) VALUES
('DEV005', 'nmap',  'open_port', 'high',   'Port 3389 (RDP) open', '{"port": 3389, "protocol": "tcp", "service": "ms-wbt-server"}'),
('DEV005', 'wazuh', 'alert',     'medium', 'Multiple failed login attempts', '{"count": 12}'),
('DEV001', 'wazuh', 'alert',     'low',    'Outdated software detected', '{}');
