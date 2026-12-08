# Mini .dynamics

A small simulator-driven controller for robotic speaker cabinets

> **Live Cloud Demo:** [https://mini-dynamics.lemonbay-754e745e.canadacentral.azurecontainerapps.io/](https://mini-dynamics.lemonbay-754e745e.canadacentral.azurecontainerapps.io/)

---

## Architecture

The system models real-world hardware-software integration by separating high-frequency telemetry from reliable control commands:

```text
Python Simulator ──(UDP Telemetry :9100)──▶ ASP.NET Core API (:5000) ──(WebSocket)──▶ Angular UI (:4200) / Electron
Python Simulator ◀──(TCP Command :9200)───  ASP.NET Core API (:5000) ◀──(REST PUT)─── Angular UI (:4200) / Electron
```

### Components

- **`sim/` (Python 3.11):** Simulates three networked loudspeaker cabinets (`cab1`, `cab2`, `cab3`). Streams telemetry packets (`T|<id>|<angle>|<temp>|<seq>`) at 10 Hz over UDP with a simulated 2% packet drop rate, and listens over TCP for `SET <id> <angle>` commands.
- **`api/` (.NET 8 / ASP.NET Core):** Background UDP listener that parses incoming telemetry, tracks dropped sequence numbers, fans updates out to connected browsers over WebSockets (`/ws/telemetry`), and exposes REST endpoints (`GET /cabinets`, `GET /stats`, `PUT /cabinets/{id}/angle`).
- **`app/` (Angular 19, RxJS, Electron):** Reactive dashboard that groups telemetry per cabinet, throttles UI updates, detects stale hardware streams in real time, and wraps into a cross-platform desktop window via Electron (supports both macOS and Windows targets).
- **`Dockerfile` & Azure Container Apps:** Multi-stage container build bundling the Angular frontend, .NET 8 API, and Python simulator into a single Linux image hosted behind an HTTPS ingress proxy on Azure.
- **`azure-pipelines.yml`:** CI pipeline running `.NET` xUnit tests, `Jest` unit tests (including RxJS marble tests), and headless `Cypress` end-to-end tests against the live simulator.

---

## How to Run Locally

### Prerequisites

- **Python 3.11+**
- **.NET 8 SDK**
- **Node.js 20+** (LTS)
- _(Optional)_ **Docker Desktop** if running via container

### Option A: Run Services Individually (Development Mode)

Open four terminals from the project root:

```bash
# 1. Start the Python loudspeaker cabinet simulator (UDP :9100, TCP :9200)
python sim/cabinet_sim.py

# 2. Start the ASP.NET Core API (HTTP/WS :5000)
dotnet run --project api/DynamicsLite.Api

# 3. Start the Angular web frontend (:4200)
cd app
npm install
npm start

# 4. (Optional) Launch the Electron desktop wrapper
cd app
npm run electron:dev
```

### Option B: Run Everything in Docker

```bash
docker build -t minidynamics .
docker run -p 8080:8080 minidynamics
```

Then open `http://localhost:8080`.

---

## Running the Automated Test Suite

The project includes unit tests for backend domain validation, unit/marble tests for frontend RxJS streams, and end-to-end browser tests driven against the live simulator:

```bash
# 1. Backend .NET unit tests (xUnit + NSubstitute)
dotnet test api

# 2. Frontend unit & RxJS marble tests (Jest)
cd app
npm test

# 3. End-to-End tests (Cypress — requires simulator, API, and Angular running)
cd app
npx cypress run
```

---
