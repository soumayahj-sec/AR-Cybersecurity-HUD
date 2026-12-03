from fastapi import APIRouter, HTTPException
from app.schemas.device import DeviceResponse
from app.services.device_service import get_device_by_id

router = APIRouter(prefix="/api/devices", tags=["devices"])

@router.get("/{device_id}", response_model=DeviceResponse)
def read_device(device_id: str):
    device = get_device_by_id(device_id)
    if device is None:
        raise HTTPException(status_code=404, detail="Device not registered")
    return device
