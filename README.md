# Mini .dynamics

A small simulator-driven controller for robotic speaker cabinets, inspired by PK Sound's `.dynamics` platform.

> **Live Cloud Demo:** [https://mini-dynamics.lemonbay-754e745e.canadacentral.azurecontainerapps.io/](https://mini-dynamics.lemonbay-754e745e.canadacentral.azurecontainerapps.io/) *(Hosted on Azure Container Apps in Canada Central; may take 5–10 seconds to wake if scaled to zero).*

![Mini .dynamics Demo](./docs/demo.gif)
*(Tip: Record a 20–30 second GIF showing live telemetry updates, setting a cabinet angle, stopping the simulator so rows switch to `STALE`, and restarting it to recover, then save it to `docs/demo.gif`.)*

---

## Architecture

The system models real-world hardware-software integration by separating high-frequency telemetry from reliable control commands:

```text
Python Simulator ──(UDP Telemetry :9100)──▶ ASP.NET Core API (:5000) ──(WebSocket)──▶ Angular UI (:4200) / Electron
Python Simulator ◀──(TCP Command :9200)───  ASP.NET Core API (:5000) ◀──(REST PUT)─── Angular UI (:4200) / Electron
```

### Components
* **`sim/` (Python 3.11):** Simulates three networked loudspeaker cabinets (`cab1`, `cab2`, `cab3`). Streams telemetry packets (`T|<id>|<angle>|<temp>|<seq>`) at 10 Hz over UDP with a simulated 2% packet drop rate, and listens over TCP for `SET <id> <angle>` commands.
* **`api/` (.NET 8 / ASP.NET Core):** Background UDP listener that parses incoming telemetry, tracks dropped sequence numbers, fans updates out to connected browsers over WebSockets (`/ws/telemetry`), and exposes REST endpoints (`GET /cabinets`, `GET /stats`, `PUT /cabinets/{id}/angle`).
* **`app/` (Angular 19, RxJS, Electron):** Reactive dashboard that groups telemetry per cabinet, throttles UI updates, detects stale hardware streams in real time, and wraps into a cross-platform desktop window via Electron (supports both macOS and Windows targets).
* **`Dockerfile` & Azure Container Apps:** Multi-stage container build bundling the Angular frontend, .NET 8 API, and Python simulator into a single Linux image hosted behind an HTTPS ingress proxy on Azure.
* **`azure-pipelines.yml`:** CI pipeline running `.NET` xUnit tests, `Jest` unit tests (including RxJS marble tests), and headless `Cypress` end-to-end tests against the live simulator.

---

## How to Run Locally

### Prerequisites
* **Python 3.11+**
* **.NET 8 SDK**
* **Node.js 20+** (LTS)
* *(Optional)* **Docker Desktop** if running via container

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

## Key Design Decisions

* **UDP for Telemetry vs. TCP for Commands:** Telemetry samples are replaced every 100 ms, so occasional packet loss is acceptable and low-overhead UDP (`SOCK_DGRAM`) avoids head-of-line blocking. Splay angle commands (`SET`) change physical hardware geometry and require guaranteed delivery, ordering, and explicit `OK` / `ERR` acknowledgment over TCP (`SOCK_STREAM`) with a 1-second timeout.
* **`decimal` Instead of `double` for Angle Validation:** Binary floating-point types (`double`) cannot represent `0.1` steps accurately (e.g., `3.1` becomes `3.1000000000000001`). Using C#'s `decimal` type ensures exact validation of the `0.0` to `10.0` range in `0.1` increments.
* **RxJS Stream Throttling & Stale Detection:** High-frequency hardware telemetry is partitioned per cabinet (`groupBy`), throttled to 4 UI updates/sec (`throttleTime`) to prevent DOM thrashing, and piped through a pure `withStale` operator (`switchMap` + `timer`) that automatically flags a cabinet `STALE` if no packets arrive within 1 second.
* **Interface-Based Transport for Testability:** `CabinetCommandService` depends on an `ICabinetTransport` abstraction rather than a concrete socket, allowing NSubstitute mocks to verify validation and timeout handling without physical hardware or open network ports.
* **Bounded Server Channels:** `TelemetryStore` uses a bounded `Channel<Telemetry>` (`DropOldest`, capacity 100) per WebSocket subscriber so a slow or stalled browser client can never cause unbounded server memory growth.
* **Hardware-in-the-Loop CI Simulator:** Running `cabinet_sim.py` inside the CI pipeline and Docker container enables full-stack integration and Cypress E2E testing without needing physical DSP hardware attached to the build agent.

---

## What I Would Do Next

* **UDP Broadcast / mDNS Discovery:** Replace hardcoded `127.0.0.1` addresses with automatic network discovery so newly connected cabinets appear dynamically.
* **Command Channel Authentication & Safety Guards:** Add token authentication and confirmation locks on destructive array movements.
* **Industry Control Protocol & Persistent Telemetry:** Adopt an open pro-audio control standard (such as AES70 / OCA) and persist historical thermal/SPL telemetry to time-series storage.
* **Mobile Companion Client:** Build a lightweight mobile view for stage technicians checking cabinet health during venue rigging.

---

## Scope Note

This is an independent engineering project built to explore real-time hardware telemetry, reactive UI state, and automated CI/CD workflows inspired by PK Sound's `.dynamics` ecosystem; it does not use PK Sound's proprietary network protocols or firmware.