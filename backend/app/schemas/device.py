from typing import List, Optional
from pydantic import BaseModel

class DeviceResponse(BaseModel):
    device_id: str
    device_type: Optional[str] = None
    ip_address: Optional[str] = None
    status: str = "unknown"
    security_status: str = "not_monitored"
    alerts: List[str] = []
    last_seen: Optional[str] = None


class FindingResponse(BaseModel):
    source: str
    finding_type: str
    severity: str
    title: str
    details: dict = {}
    detected_at: Optional[str] = None
