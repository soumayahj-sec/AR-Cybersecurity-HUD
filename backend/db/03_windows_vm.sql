INSERT INTO devices (device_id, device_type, ip_address, status, security_status, alerts, last_seen) VALUES
('DEV006', 'Windows VM', '192.168.107.103', 'online', 'not_monitored', '{}', NULL)
ON CONFLICT DO NOTHING;
