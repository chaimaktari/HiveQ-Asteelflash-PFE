<div align="center">

# HiveQ — Traceability & Quality Control Platform for SMT Electronics Manufacturing

**Final-year engineering project (PFE) · Asteelflash Tunisia · February – August 2025**

A web platform that replaces paper-based tracking on SMT (CMS) production lines with end-to-end digital traceability, automated quality checks, real-time KPIs and an on-premise AI assistant.

![.NET](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![Razor Pages](https://img.shields.io/badge/Razor_Pages-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![Python](https://img.shields.io/badge/Python_3.11-3776AB?style=flat-square&logo=python&logoColor=white)
![pandas](https://img.shields.io/badge/pandas-150458?style=flat-square&logo=pandas&logoColor=white)
![Power BI](https://img.shields.io/badge/Power_BI-F2C811?style=flat-square&logo=powerbi&logoColor=black)
![Ollama](https://img.shields.io/badge/Ollama-Qwen2.5--3B-000000?style=flat-square&logo=ollama&logoColor=white)
![Scrum](https://img.shields.io/badge/Agile-Scrum-0052CC?style=flat-square&logo=jira&logoColor=white)

</div>

> 📄 This repository contains the **August 2025 version** of the application — Sprints 1 to 3 complete (prototypes, SMT steps, PDCA, series tracking, PPM / FPY / scrap score cards, flash audits, product management, dashboard). The AI assistant and Power BI reporting from Sprint 4 are documented below from the project report.

---

## 📌 Context & problem

Asteelflash Tunisia assembles electronic boards on SMT lines through a multi-step process (laser marking, solder-paste printing, SPI, pick-and-place, reflow, AOI, X-ray…). Before this project, defects, changes and validations were recorded **on paper**, which caused:

- **Lost information** — critical records were scattered, forgotten or misplaced.
- **No root-cause traceability** — when a board was defective, the faulty step could rarely be identified.
- **Slow, error-prone operations** — manual data entry and manual file cross-checks.
- **No real-time visibility** — no live PPM, FPY or scrap indicators for decision-making.
- **Hard audits** — compliance and quality audits lacked a digital history.

Commercial MES / traceability suites (Cogiscan, Cybord, iTAC.MES) were analysed, but their cost and integration effort justified a **custom solution tailored to the plant's processes**.

## ✅ Solution

**HiveQ** digitizes the whole prototype-to-series flow: every board, step, defect and corrective action is recorded, historized and measurable.

| Area | What the platform does |
| --- | --- |
| **Prototype management** | Create, validate, assign and track prototypes; full history per prototype; detailed production follow-up. |
| **SMT process steps** | Guided input for each step — VPP, Laser, Screen printing (DEK), SPI, Pick-and-place, Reflow oven, FAI, KPI, AOI, X-ray (RX) and final board validation. |
| **Automated prototype validation** | Python engine cross-checks the **PLM bill of materials** against the **machine placement program** before a prototype can go to a line. |
| **Series production tracking** | Board reference catalogue (Excel import), part numbers, tracking per reference, hourly tracking, defect declaration with photos, scrap management. |
| **Quality & PDCA** | Deviation requests, PDCA (Plan-Do-Check-Act) corrective actions with lifecycle tracking and **automatic e-mail reminders** when deadlines are exceeded. |
| **Flash audits** | Technicians fill the 8 quality criteria per station; engineers review results and an audit summary scores each line. |
| **KPIs & analytics** | Automatic computation of **FPY, board PPM, component PPM, NG and scrapped boards**; daily / weekly / monthly PPM; Top 5 defects; Top 5 defective references. |
| **Business Intelligence** | Power BI dashboards connected live to SQL Server (DirectQuery). |
| **AI assistant** | Chat interface (in French) answering questions about prototypes, hourly tracking and production — powered by a **local LLM**, so no data leaves the plant. |
| **Security & users** | JWT authentication stored in HttpOnly cookies, role-based permissions (Admin, Quality Engineer, Technician, Operator), password reset. |

## 🏗️ Architecture

Layered monolith with clear separation of concerns:

```text
┌────────────────────────────────────────────────────────────────┐
│ Web layer        ASP.NET Core · Razor Pages · JWT (HttpOnly)   │
├────────────────────────────────────────────────────────────────┤
│ Application Core Domain entities · business rules · services   │
├────────────────────────────────────────────────────────────────┤
│ Infrastructure   EF Core · SQL Server · e-mail · Excel import  │
├────────────────────────────────────────────────────────────────┤
│ Hosted service   PdcaReminderService (automatic e-mail alerts) │
└────────────────────────────────────────────────────────────────┘
        │                        │                       │
        ▼                        ▼                       ▼
 Python 3.11 + pandas     Ollama (localhost:11434)   Power BI (DirectQuery)
 PLM / PROG validation    Qwen2.5-3B assistant       KPI dashboards
```

### Design patterns
- **Repository + Unit of Work** with a generic repository (`IGenericRepository<T>`, `IUnitOfWork`).
- **Service layer** behind interfaces, wired through ASP.NET Core **dependency injection**.
- **DTO / record** objects between the UI and the domain.
- **Background hosted service** for scheduled PDCA reminders.
- **Audit log** service tracking user actions.
- **EF Core code-first** with migrations.

### Project structure

```text
Asteel.sln
├── Examen.ApplicationCore/      # Domain & business logic
│   ├── Domain/Entite/           # Entities (prototypes, SMT steps, series, defects, PDCA…)
│   ├── IRepository/             # Repository contracts
│   ├── InterfacesService/       # Service contracts (Auth, Proto, Pre-series, Series)
│   ├── Services/                # Business services, ScoreCard services (PPM, FPY, audit flash, scrap), dashboard
│   ├── Record/                  # DTOs
│   └── PythonScripts/           # comparer_excel.py (PLM ↔ PROG) · kpi_extractor.py (AOI KPIs)
├── Examen.Infrastructure/       # Data access
│   ├── config/                  # EF Core entity configurations
│   ├── Repository/              # Repository implementations
│   └── Migrations/              # EF Core migrations
├── Examen.WEB/                  # Presentation
│   ├── Pages/Auth/              # Login, sign-up, password reset
│   ├── Pages/BackOfficeAdmin/   # Users, NPI, PDCA details
│   ├── Pages/Proto/             # Add / validate prototypes, defects, history
│   ├── Pages/Production/        # VPP, Laser, DEK, SPI, Machine, Oven, FAI, KPI, AOI, RX, board validation
│   ├── Pages/Serie/             # Series tracking, hourly tracking, PPM, Top 5 defects, flash audits
│   └── Controlleur/             # API controllers (prototypes, SMT steps, series, ScoreCard, dashboard)
└── Examen.Console/
```

## ⭐ Technical highlights

### 1. Automated PLM ↔ placement-program validation (Python)
Before a prototype is released, the BOM from PLM must match the pick-and-place machine program. This was a manual check on files with **1,000+ references**.

- **Smart detection** — identifies each file type (PLM vs PROG) from its columns and tolerates format variations.
- **Normalization engine** — standardizes case, spaces and special characters; handles multiple and composite references.
- **Business filters** — excludes `SKIP` (non-critical) components and Level-0 rows, applies plant-specific rules.
- **Diagnostic report** — on failure, lists mismatches by type (part numbers, BOM references), missing / extra items with location, and corrective recommendations.

> ⏱️ **Validation time reduced from 15–20 minutes to ~30 seconds**, with no transcription or omission errors and a full audit trail.

### 2. Excel-driven KPI automation
Importing the Excel export of the **AOI machine** for a board reference and line automatically fills the AOI/SPI tables and computes **FPY, board PPM, component PPM, scrap, NG boards and produced quantity** — no manual data entry.

### 3. On-premise AI assistant (Ollama + Qwen2.5-3B)
- Typed `HttpClient` registered through ASP.NET Core dependency injection, calling Ollama's REST API (`POST /api/generate`) on `localhost:11434`.
- Tuned for factual answers: `temperature 0.1`, `top_p 0.9`, `num_predict 2000`, non-streamed responses, 5-minute timeout for complex queries.
- Production context retrieved with **EF Core + LINQ** and injected into the prompt (RAG-style); entities extracted with regular expressions.
- Fully local: **no production data sent to the cloud**, no recurring API cost, ~2–4 s average response time.

### 4. Real-time Power BI reporting
DirectQuery connection to SQL Server views (e.g. top defective references, production vs non-conformities per line) — a single source of truth with live data and no duplication.

## 🚀 Getting started

**Prerequisites:** .NET 6 SDK · SQL Server / LocalDB · Python 3.11 with `pandas` and `openpyxl` · (optional) Ollama with `qwen2.5:3b`

```bash
git clone https://github.com/chaimaktari/HiveQ.git
cd HiveQ

# 1. Python dependencies (used for PLM/PROG validation and KPI extraction)
pip install pandas openpyxl

# 2. Secrets — never stored in the repository
#    Copy Examen.WEB/.env.example to Examen.WEB/.env and fill in your values
#    (loaded at startup with DotNetEnv)
cp Examen.WEB/.env.example Examen.WEB/.env

# 3. Database
dotnet ef database update --project Examen.Infrastructure --startup-project Examen.WEB

# 4. Run (from the web project so relative paths resolve)
cd Examen.WEB && dotnet run
```

> In production, provide the same settings as environment variables: `Jwt__Key`, `SmtpSettings__SenderEmail`, `SmtpSettings__SenderPassword`, `ConnectionStrings__conn`.
>
> Uploaded files are stored in `Examen.WEB/wwwroot/Uploads/` and are git-ignored. The series defect tracking expects a reference file at `wwwroot/Uploads/DefautsDetectes/defauts_detectes.xlsx`.

## 🧰 Tech stack

| Layer | Technologies |
| --- | --- |
| **Backend** | C#, ASP.NET Core 6, Entity Framework Core 7, LINQ, dependency injection, Swagger, BCrypt, EPPlus / ExcelDataReader |
| **Frontend** | Razor Pages, HTML, CSS, JavaScript |
| **Security** | JWT in HttpOnly cookies, BCrypt password hashing, role-based authorization, audit logs |
| **Database** | SQL Server |
| **Automation** | Python 3.11, pandas (Excel processing) |
| **AI** | Ollama, Qwen2.5-3B (local LLM) |
| **BI** | Power BI Desktop & Service (DirectQuery) |
| **Tooling** | Visual Studio 2022, Git / GitHub, Postman, draw.io (UML) |
| **Method** | Agile Scrum — Sprint 0 (analysis) + 4 delivery sprints |

## 🗓️ Delivery (Scrum)

| Sprint | Scope |
| --- | --- |
| **Sprint 0** | Requirements, actors, use cases, class diagram, product backlog, architecture |
| **Sprint 1** | Authentication, registration, user & role management, password reset |
| **Sprint 2** | Prototypes, automated file validation, SMT steps (VPP → board validation), deviations, PDCA, e-mail reminders |
| **Sprint 3** | Series production: references (Excel import), tracking per reference, hourly tracking, defects, scrap, PPM, Top 5 defects, flash audits |
| **Sprint 4** | Power BI dashboards and AI assistant |

## 👥 Users & roles

- **Administrator** — users, roles, permissions and platform settings.
- **Quality Engineer** — validates prototypes, assigns staff, defines preventive defects, manages PDCAs, analyses PPM / scrap / Top 5 defects.
- **Production Technician** — fills SMT steps, declares defects (with photos), PDCAs and deviations, performs flash audits.
- **Operator** — production data entry on assigned steps.

## 📈 Impact

- Paper-based tracking replaced by a **centralized, historized digital record** for every prototype and board reference.
- **Root-cause analysis** made possible through step-by-step traceability.
- Prototype file validation **~30× faster** and error-free.
- **Real-time KPIs** (PPM, FPY, scrap) for engineers and quality managers.
- Audit-ready history for quality compliance.

## 👩‍💻 My role

I designed and developed the platform end to end, working with the quality and production teams in Scrum: requirements analysis and UML modelling, database design, backend and Razor UI, Python validation engine, KPI automation, Power BI dashboards and the local AI assistant integration.

---

<div align="center">

**Chaima Ktari** · Software Engineer · [LinkedIn](https://www.linkedin.com/in/chaima-ktari-544a321ba/) · [Portfolio](https://chaimaktari.github.io/Portfolio/) · [ktarichaima6@gmail.com](mailto:ktarichaima6@gmail.com)

</div>
