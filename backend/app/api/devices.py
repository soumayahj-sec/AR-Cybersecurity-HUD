from typing import List
from fastapi import APIRouter, HTTPException
from app.schemas.device import DeviceResponse, FindingResponse
from app.services.device_service import get_device_by_id, get_findings_for_device

router = APIRouter(prefix="/api/devices", tags=["devices"])

@router.get("/{device_id}", response_model=DeviceResponse)
def read_device(device_id: str):
    device = get_device_by_id(device_id)
    if device is None:
        raise HTTPException(status_code=404, detail="Device not registered")
    return device


@router.get("/{device_id}/findings", response_model=List[FindingResponse])
def read_findings(device_id: str):
    if get_device_by_id(device_id) is None:
        raise HTTPException(status_code=404, detail="Device not registered")
    return get_findings_for_device(device_id)
