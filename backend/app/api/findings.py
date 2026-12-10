from typing import List
from fastapi import APIRouter, Depends, HTTPException
from app.api.auth import require_api_key
from app.schemas.finding import FindingCreate
from app.services.finding_service import insert_findings

router = APIRouter(
    prefix="/api/findings",
    tags=["findings"],
    dependencies=[Depends(require_api_key)],
)

@router.post("", status_code=201)
def create_findings(items: List[FindingCreate]):
    if not items:
        raise HTTPException(status_code=400, detail="Send at least one finding")
    missing, count = insert_findings(items)
    if missing:
        raise HTTPException(status_code=404, detail="Device not registered: " + ", ".join(missing))
    return {"inserted": count}
