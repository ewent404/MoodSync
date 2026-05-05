# Quickstart: Team Daily Goal Tracker with Mood Sync

**Branch**: `001-mood-sync-dashboard`
**Date**: 2025-12-02

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) with npm
- A code editor (VS Code recommended)

## Quick Setup

### 1. Clone and Navigate

```bash
cd MoodSync2
git checkout 001-mood-sync-dashboard
```

### 2. Start Backend

```bash
cd backend/MoodSync.Api
dotnet restore
dotnet run
```

Backend runs at: `http://localhost:5000`

The SQLite database (`moodsync.db`) is created automatically on first run with 5 sample team members.

### 3. Start Frontend (New Terminal)

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at: `http://localhost:5173`

## Verify Installation

1. Open `http://localhost:5173` in your browser
2. You should see 5 team member cards (Alice, Bob, Carol, David, Eva)
3. Each card shows name, mood emoji (😐 neutral), and "0/0" goals

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/team-members` | Get all team members with goals |
| GET | `/api/team-members/{id}` | Get single team member |
| POST | `/api/goals` | Add a new goal |
| PUT | `/api/goals/{id}/complete` | Mark goal complete |
| PUT | `/api/moods` | Update team member mood |
| GET | `/api/stats` | Get team statistics |

## Test API with curl

```bash
# Get all team members
curl http://localhost:5000/api/team-members

# Add a goal for Alice (id=1)
curl -X POST http://localhost:5000/api/goals \
  -H "Content-Type: application/json" \
  -d '{"teamMemberId": 1, "description": "Complete code review"}'

# Mark goal complete (id=1)
curl -X PUT http://localhost:5000/api/goals/1/complete

# Update Alice's mood to Happy
curl -X PUT http://localhost:5000/api/moods \
  -H "Content-Type: application/json" \
  -d '{"teamMemberId": 1, "mood": "Happy"}'

# Get team stats
curl http://localhost:5000/api/stats
```

## Project Structure

```
MoodSync2/
├── backend/
│   └── MoodSync.Api/
│       ├── Program.cs          # Entry point + Minimal API
│       ├── Endpoints/          # API endpoint groups
│       ├── Models/             # Data models
│       ├── Data/               # DB initialization + queries
│       └── moodsync.db         # SQLite database (auto-created)
│
├── frontend/
│   ├── src/
│   │   ├── components/         # Vue components
│   │   ├── composables/        # State management
│   │   ├── types/              # TypeScript types
│   │   ├── api/                # API client
│   │   └── App.vue             # Main component
│   ├── package.json
│   └── vite.config.ts
│
└── specs/
    └── 001-mood-sync-dashboard/
        ├── spec.md             # Feature specification
        ├── plan.md             # Implementation plan
        ├── research.md         # Technical decisions
        ├── data-model.md       # Database schema
        ├── quickstart.md       # This file
        └── contracts/          # API contracts
```

## Common Tasks

### Reset Database

Delete `backend/MoodSync.Api/moodsync.db` and restart the backend. A fresh database with seed data will be created.

### Change Port

**Backend**: Edit `Properties/launchSettings.json` or use `dotnet run --urls http://localhost:PORT`

**Frontend**: Edit `vite.config.ts` server.port setting

### View API Documentation

After starting the backend, visit `http://localhost:5000/swagger` for interactive API documentation (if Swagger is enabled).

## Troubleshooting

### CORS Errors
Ensure backend is running on port 5000 and frontend on 5173. CORS is configured for this specific combination.

### Database Locked
Only one application instance should access the SQLite file. Stop any existing backend processes.

### Port Already in Use
Kill existing processes or change ports as described above.

### npm install fails
Delete `node_modules` and `package-lock.json`, then run `npm install` again.
