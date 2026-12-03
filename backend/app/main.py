from fastapi import FastAPI
from app.api import devices

app = FastAPI(title="AR Cybersecurity HUD API")
app.include_router(devices.router)

@app.get("/health")
def health():
    return {"status": "ok"}
