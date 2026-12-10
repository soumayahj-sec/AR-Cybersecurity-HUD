from typing import Any, Dict, Literal
from pydantic import BaseModel, Field

class FindingCreate(BaseModel):
    device_id: str = Field(min_length=1, max_length=20)
    source: Literal["nmap", "wazuh", "recognition"]
    finding_type: str = Field(min_length=1, max_length=30)
    severity: Literal["info", "low", "medium", "high", "critical"] = "info"
    title: str = Field(min_length=1, max_length=200)
    details: Dict[str, Any] = {}
