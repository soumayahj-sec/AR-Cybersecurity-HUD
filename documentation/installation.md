# Backend installation guide (owner: Hiba)

Runs the FastAPI API and the PostgreSQL database in Docker on an Ubuntu server.

## 1. Requirements
- Ubuntu Server 24.04/26.04 (VM or physical), 2 CPUs, 4 GB RAM, 25 GB disk
- If using a VM (VirtualBox): network adapter set to **Bridged Adapter** (Wi-Fi card), otherwise phones cannot reach it
- Internet access for the first build
- A GitHub account with access to the repository

## 2. Install Docker and Git
```bash
sudo apt update
sudo apt install -y docker.io docker-compose-v2 git openssh-server
sudo usermod -aG docker $USER
```
Log out and back in, then check:
```bash
docker --version
docker compose version
docker run hello-world
```

## 3. Get the code
```bash
git clone https://github.com/soumayahj-sec/AR-Cybersecurity-HUD.git
cd AR-Cybersecurity-HUD
```
The repository is private. Use your GitHub username and a Personal Access Token (classic, `repo` scope) as the password. Never commit or share the token.

## 4. Configure secrets
```bash
cp backend/.env.example .env
nano .env
```
Set a strong `POSTGRES_PASSWORD`. Add an API key for write requests:
```bash
echo "API_KEY=$(openssl rand -hex 16)" >> .env
```
Remove the `API_KEY=change_me` line from `.env` if it is also present, so only one `API_KEY` remains.
`.env` is in `.gitignore` and must never be committed.

## 5. Start the server
```bash
docker compose up -d --build
docker compose ps
```
Both services should be running (`db` healthy, `api` up on port 8000).

## 6. Find the server IP
```bash
ip a
```
Use the `192.168.x.x` or `172.x.x.x` address of the main interface. It changes with the network, so check it before every test.

## 7. Test
```bash
curl http://localhost:8000/health
curl http://localhost:8000/api/devices/DEV001
curl http://localhost:8000/api/devices/DEV005/findings
```
From another device on the same network, open `http://<SERVER_IP>:8000/docs`.

Test devices: DEV001 (warning), DEV002 (secure), DEV003 (offline), DEV004 (unknown), DEV005 (critical).

## 8. Daily commands
| Task | Command |
|---|---|
| Start | `docker compose up -d` |
| Stop (keeps data) | `docker compose down` |
| Logs | `docker compose logs api` |
| Rebuild after code change | `docker compose up -d --build` |
| Reset the database (deletes all data) | `docker compose down -v` then `docker compose up -d --build` |

The SQL files in `backend/db/` (`01_init.sql`, `02_findings.sql`) only run when the database volume is created for the first time. On an existing database, apply new SQL manually with `docker compose exec -T db sh -c 'psql -U $POSTGRES_USER -d $POSTGRES_DB' < backend/db/<file>.sql`.

## 9. Troubleshooting
| Problem | Fix |
|---|---|
| `permission denied` on Docker | Log out and back in after `usermod` |
| Phone cannot open the API | Same network? VM on Bridged mode? Run `sudo ufw allow 8000/tcp` if the firewall is active. Some Wi-Fi networks block device-to-device traffic: use a phone hotspot |
| Address typed in Google search | Type it in the browser address bar, starting with `http://` |
| 401 on POST /api/findings | Missing or wrong `X-API-Key` header |
| Git 403 / authentication failed | Use a classic token with `repo` scope and make sure you are a collaborator |

## 10. Security notes
- Only port 8000 is published. PostgreSQL is reachable only inside the Docker network.
- SQL queries are parameterised.
- Write endpoints require the `X-API-Key` header.
- Limitations: plain HTTP and a single shared key. Acceptable for a lab network only.
