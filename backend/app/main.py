from fastapi import FastAPI
from app.api import devices, findings

app = FastAPI(title="AR Cybersecurity HUD API")
app.include_router(devices.router)
app.include_router(findings.router)

@app.get("/health")
def health():
    return {"status": "ok"}
