# 🍱 Tiffin Delivery Logistics & Subscription Platform

An end-to-end logistics, subscription, and segregation system for school tiffin delivery, powered by **.NET 10 Web API** (Azure-ready) and **Angular with Capacitor JS**.

---

## 🚀 Key Features

1. **Daily Operational Workflow**:
   - **Leg 1 (Doorstep Pickup)**: Area riders follow optimized routes in their assigned city & area, scanning student tiffin QR codes.
   - **Leg 2 (Hub Handover)**: Area riders batch-deposit collected tiffins at the central sorting hub.
   - **Leg 3 (QR Segregation)**: High-speed QR scanning desk at the hub instantly segregates tiffins school-wise into designated insulated crates (e.g. `CRATE-ST-XAV-01`).
   - **Leg 4 (School Delivery)**: Delivery riders drop off crates at school reception before the lunch bell, recording receiver sign-off.
2. **Student & Parent Mobile App**:
   - Monthly meal subscriptions (22/26 meals) with live remaining days countdown.
   - Real-time journey stepper (`Scheduled` ➔ `Collected` ➔ `Hub Sorted` ➔ `Delivered`).
   - **Absence & Holiday Marker**: Pausing before cutoff (7:30 AM) preserves meal credits (no deduction for sick/holiday days).
   - Low-balance alerts & one-tap online renewal when $\le 3$ meals remain.
   - Waterproof high-contrast QR sticker generator for tiffin boxes.
3. **Rider Mobile App**:
   - Route manifests filtered by assigned City & Area.
   - One-tap QR code verification on doorstep pickup.
   - Direct parent call button and door-locked exception reporting.
   - Hub handover and school bulk delivery confirmation.
4. **Admin & Hub Web Portal**:
   - Real-time operational room with live counters across all stages.
   - High-speed Hub Segregation scanner console with live crate progress tables.
   - Master setup: Cities, Areas, Schools (with lunch timings & drop gates), Collection Hubs.
   - Rider onboarding and multi-area allocation.

---

## 🛠️ Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Backend** | .NET 10 (`net10.0`), ASP.NET Core Web API, Entity Framework Core 10 |
| **Database** | SQLite (zero-config local dev) / Azure SQL Database (cloud production) |
| **Real-Time Push** | SignalR Hubs (`/hubs/delivery`) |
| **Security** | JWT Authentication, BCrypt password hashing |
| **QR Code Engine**| QRCoder (server-side generation) & HTML5 camera scanning |
| **Frontend & Mobile** | Angular (v22 Standalone Components & Signals) + Capacitor JS |
| **Cloud Deployment** | Azure App Service / Azure Container Apps, Azure Bicep, Docker |

---

## 📁 Repository Structure

```
Litmus/
├── backend/
│   ├── TiffinService.slnx
│   ├── Dockerfile
│   ├── azure-deploy.bicep
│   ├── src/
│   │   ├── TiffinService.Domain/            # Entities, Enums, Models
│   │   ├── TiffinService.Application/       # DTOs, ManifestService, QrService
│   │   ├── TiffinService.Infrastructure/    # EF Core 10 DbContext, Seed Data, JWT
│   │   └── TiffinService.Api/               # ASP.NET Core 10 API, Controllers, Swagger
│   └── tests/
│       └── TiffinService.Tests/             # xUnit Test Suite
│
├── frontend/
│   ├── angular.json
│   ├── package.json
│   └── projects/
│       ├── shared/                          # Shared Models & ApiService
│       ├── admin-portal/                    # Operations Dashboard & Hub Segregation
│       ├── rider-app/                       # Mobile App for Home & School Riders
│       │   └── capacitor.config.ts
│       └── parent-app/                      # Mobile App for Student Parents
│           └── capacitor.config.ts
│
├── package.json                             # Root monorepo runner
└── README.md
```

---

## ⚡ Quick Start

### 1. Run Automated Tests
```bash
npm run test:backend
```
*(Runs the xUnit suite validating daily manifest generation, absence exclusion, and hub sorting logic).*

### 2. Start Backend API (.NET 10)
```bash
npm run start:backend
```
- API will start on **`http://localhost:5000`**
- Interactive Swagger documentation available at **`http://localhost:5000`**

### 3. Start Frontend Applications (Angular + Capacitor)

Open separate terminal windows for each:

* **Admin & Hub Portal**:
  ```bash
  npm run start:admin
  ```
  *(Opens on `http://localhost:4200`)*

* **Rider Mobile App**:
  ```bash
  npm run start:rider
  ```
  *(Opens on `http://localhost:4201`)*

* **Parent Mobile App**:
  ```bash
  npm run start:parent
  ```
  *(Opens on `http://localhost:4202`)*

---

## 🔑 Demo Seed Accounts

The system automatically initializes test accounts upon first startup:

| Role | Phone | Password | Details |
| :--- | :--- | :--- | :--- |
| **Admin** | `9999999999` | `Admin@123` | Full access to operations, hub segregation, riders & schools |
| **Rider** | `9820011111` | `Rider@123` | Assigned to Mumbai -> Andheri East, Vehicle: MH-02-BT-4512 |
| **Parent** | `9820033333` | `Parent@123` | Children: *Aarav Sharma* (St. Xavier's) & *Ananya Sharma* (DPS) |

---

## ☁️ Azure Deployment

1. **Deploy Azure Infrastructure with Bicep**:
   ```bash
   az group create --name rg-tiffin-prod --location centralindia
   az deployment group create --resource-group rg-tiffin-prod --template-file backend/azure-deploy.bicep --parameters administratorLoginPassword='YourStrongPassword123!'
   ```
2. **Containerize with Docker**:
   ```bash
   docker build -t tiffinservice-api:latest -f backend/Dockerfile backend/
   ```
