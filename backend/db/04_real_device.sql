-- DEV001 becomes the real Windows VM scanned by Nmap
UPDATE devices
SET device_type = 'Windows VM',
    ip_address = '192.168.107.103',
    status = 'online',
    security_status = 'not_monitored',
    alerts = '{}',
    last_seen = NULL
WHERE device_id = 'DEV001';

-- remove the invented finding that belonged to the old fake DEV001
DELETE FROM findings
WHERE device_id = 'DEV001' AND source = 'wazuh' AND title = 'Outdated software detected';

-- if the Nmap finding was already sent to DEV006, move it to DEV001
UPDATE findings SET device_id = 'DEV001' WHERE device_id = 'DEV006';

-- DEV006 is no longer needed
DELETE FROM devices WHERE device_id = 'DEV006';
