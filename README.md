# Wealth AI Sandbox

A full-stack portfolio application exploring **local AI intent routing, semantic vector search, structured LLM parameter extraction, and voice-driven UI workflows** in a wealth management domain.
Built with **ASP.NET Core**, **Dapper**, **SQL Server**, **Ollama** (running locally via Docker), and **React / Redux-Saga**.

---

## Key Features

- **Two-Stage Hybrid Intent Router:**
  Combines deterministic keyword fast-paths with SIMD-accelerated dot-product similarity (TensorPrimitives.Dot) over pre-normalized, SQL-stored VARBINARY embeddings (mxbai-embed-large), eliminating redundant magnitude calculations during search.
  Classifies whether a user wants to **filter data** or **navigate to a workspace**, routing low-confidence or unrelated queries to a safe fallback page.
- **Structured Filter Extraction via Local LLM:**
  Uses `qwen2.5:1.5b` with Ollama's native JSON mode (`Format = "json"`), deterministic temperature (`0.0`), and bounded context windows (`NumCtx = 1024`).
  Translates natural language into structured `AssignmentFilter` parameters (`Custodian`, `Program`, `Strategy`, `AccountName`, `PortfolioName`, `Type`, `MonitorStatus`).
- **Self-Populating Vector Pipeline, Model Warm-Up & Caching:**
  A non-blocking .NET `BackgroundService` automatically detects unembedded rows on startup, generates vector embeddings in batches, stores them in SQL Server, and pre-warms both Ollama models in memory.
  Active vectors are cached in `IMemoryCache` with automatic invalidation upon updates.
- **Voice & Text Command Bar:**
  Integrates the browser's native Web Speech API (`Alt + V` shortcut or microphone button) with real-time interim transcription, clickable sample prompts, and a responsive mobile-friendly layout.
- **Zero-Config Docker Infrastructure:**
  Uses Docker Compose with a health-checked `curl` sidecar container to automatically pull required Ollama models on first boot.

---

## Architecture Overview

```text
[React + Redux-Saga UI]  (Voice / Text Input + Sample Prompts)
          │
          ▼  POST /api/intentrouter/route
[ASP.NET Core Web API]
   ├── 1. Keyword Fast-Path ("filter", "where", "how", "navigate")
   ├── 2. Vector Embedding (Ollama: mxbai-embed-large)
   │        └── Cosine Similarity (TensorPrimitives) vs. IMemoryCache / SQL Server
   └── 3. Route Execution:
            ├── Navigation Intent ──► Resolves TargetUrl (or /not-found fallback)
            └── Filter Intent     ──► Structured JSON Extraction (Ollama: qwen2.5:1.5b)
                                            │
                                            ▼  GET /api/assignments/search
                                   [Dapper + SQL Server] (Dynamic Parameterized Query)
```

---

## Tech Stack

- **Backend:** C#, ASP.NET Core Web API, Dapper, `System.Numerics.Tensors` (`TensorPrimitives`), `IMemoryCache`, `OllamaSharp`, xUnit, NSubstitute
- **Frontend:** React, Vite, Redux, Redux-Saga, React Router, Axios, SCSS, Web Speech API
- **AI & Infrastructure:** Docker Compose, Microsoft SQL Server 2022, Ollama (`mxbai-embed-large` + `qwen2.5:1.5b`)

---

## Project Structure

```text
local-ai-sandbox/
├── docker-compose.yml              # SQL Server 2022, Ollama, and automatic model-pull sidecar
├── .env.example                    # Environment variable template for Docker Compose
├── database/
│   ├── 01_schema.sql               # Idempotent database, table, and index creation script
│   └── 02_seed.sql                 # Synthetic financial assignments and sample intent phrases
└── WealthAiSandbox/
    ├── WealthAiSandbox.slnx        # .NET Solution file
    ├── WealthAiSandbox.Server/     # ASP.NET Core backend, Dapper repositories, AI services
    ├── WealthAiSandbox.Tests/      # xUnit + NSubstitute unit tests
    └── wealthaisandbox.client/     # React + Redux-Saga + Vite frontend
```

---

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/en-us/download) (.NET 9+)
- [Node.js](https://nodejs.org) (v20+)
- [Docker Desktop](https://docker.com)
- Visual Studio 2022+ (or VS Code / Rider)

### 1. Configure Environment Variables & Start Docker Containers
From the root `local-ai-sandbox/` directory:

1. Copy `.env.example` to `.env`:
   ```bash
   cp .env.example .env
   ```
2. Open `.env` and set `MSSQL_SA_PASSWORD` to a strong SQL Server password.
3. Start SQL Server and Ollama:
   ```bash
   docker compose up -d
   ```

> **Note:** On the very first run, the `ollama-model-loader` sidecar container will automatically download `mxbai-embed-large` (~670 MB) and `qwen2.5:1.5b` (~1.0 GB).
> You can monitor progress with `docker logs -f sandbox_ollama_loader`.

### 2. Initialize the SQL Server Database
Connect to `localhost,1433` (User: `sa`, Password: value from your `.env` file) using SSMS, Azure Data Studio, or `sqlcmd`, and execute the scripts in order:
1. `database/01_schema.sql`
2. `database/02_seed.sql`

*(Vector embeddings are intentionally `NULL` in `02_seed.sql`—the backend's `EmbeddingStartupService` will automatically generate and persist them on first launch).*

### 3. Configure .NET User Secrets
Navigate to the server project folder and store your local connection string securely outside source control:

```bash
cd WealthAiSandbox/WealthAiSandbox.Server
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=FinanceDB;User Id=sa;Password=YOUR_PASSWORD_HERE;TrustServerCertificate=True;"
```

### 4. Trust the Local HTTPS Dev Certificate (First-Time Setup)
Because the Vite dev server proxies `/api` requests over HTTPS using ASP.NET Core's local development certificate, trust the certificate if you haven't already:

```bash
dotnet dev-certs https --trust
```

### 5. Run the Application
- **Visual Studio:** Open `WealthAiSandbox/WealthAiSandbox.slnx` and press **F5** (or click **Run**). Both the ASP.NET Core API and the Vite React client will start automatically.
- **Unit Tests:** Run `dotnet test` from the `WealthAiSandbox/` folder.

---

## Example Prompts to Try

Click any sample chip in the UI, type a query, or press **`Alt + V`** to speak:
- **Filter Queries:** `"Custodian Schwab"`, `"Program Wealth Builder"`, `"Strategy Balanced Income"`, `"Filter by Errored status"`
- **Navigation Queries:** `"Create a new 401K allocation plan"`, `"Where do I configure account custodian settings?"`
- **Fallback Handling:** Any unrelated or low-confidence input (e.g., `"go for a walk"`) safely routes to `/not-found` rather than guessing an unrelated workspace.

---

## Engineering Trade-offs & Observations

- **Multi-Model Local Inference Optimization:**
  Running `mxbai-embed-large` and `qwen2.5:1.5b` locally via Docker eliminates API costs and keeps financial queries private.
  To prevent model-swapping overhead between sequential embedding and JSON extraction calls, Docker is configured with `OLLAMA_MAX_LOADED_MODELS=2` and `OLLAMA_KEEP_ALIVE=24h`, paired with a startup background warm-up service so queries execute in ~1 second or sub-second.
- **Semantic Overlap Across Intents:**
  In vector similarity search, queries sharing domain keywords across different intent types (e.g., *"assignments with errors"* vs. the *"Fix Assignments Monitor Errors"* navigation page) can occasionally favor the navigation target.
  Tuning similarity thresholds and sample phrases mitigates most collisions, though explicit UI filter controls remain the most deterministic choice for high-precision production workflows.
- **Browser Speech Recognition Accuracy:**
  The browser's built-in Web Speech API is lightweight and requires zero external audio dependencies, though transcription accuracy varies by microphone and accent (e.g., occasionally mishearing `"filter"` as `"theater"`).
  In a production environment, pairing dedicated structured filter dropdowns with an AI command bar provides the best reliability.