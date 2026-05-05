# Implementation Plan: Team Daily Goal Tracker with Mood Sync

**Branch**: `001-mood-sync-dashboard` | **Date**: 2025-12-02 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-mood-sync-dashboard/spec.md`

## Summary

Build a minimal full-stack web application for small teams to track daily goals and monitor team morale. The dashboard displays team member cards with mood emojis and goal lists. Users can add goals, mark them complete, and update mood states. A stats panel shows team completion percentage and mood distribution. Technology stack: Vue 3/TypeScript/DaisyUI frontend + .NET 8/Dapper/SQLite backend.

## Technical Context

**Language/Version**: C# (.NET 8), TypeScript 5.x
**Primary Dependencies**:
- Backend: ASP.NET Core Minimal API, Dapper, Microsoft.Data.Sqlite
- Frontend: Vue 3, Vite, DaisyUI, Tailwind CSS, Axios
**Storage**: SQLite (local file: `moodsync.db`)
**Testing**: Manual integration testing (no automated tests per MVP scope)
**Target Platform**: Desktop web browser (local development only)
**Project Type**: Web application (frontend + backend)
**Performance Goals**: Page load < 2 seconds, API responses < 500ms
**Constraints**: Local-only deployment, no authentication, desktop-only
**Scale/Scope**: Single team (5-10 members), single dashboard page

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. MVP-First Development | PASS | 4 vertical user stories, each independently testable |
| II. Full-Stack Vertical Slices | PASS | Each story delivers database→API→UI value |
| III. Explicit Technology Constraints | PASS | Using exact stack from requirements.md |
| IV. Out-of-Scope Enforcement | PASS | No auth, history, analytics, mobile, dark mode |
| V. Simplicity Over Abstraction | PASS | Direct Dapper queries, flat component structure |

**Quality Gates**:
- [x] Each API endpoint has corresponding frontend consumer
- [x] Each database table used by at least one API endpoint
- [x] Frontend handles API error states
- [x] TypeScript strict mode enabled

## Project Structure

### Documentation (this feature)

```text
specs/001-mood-sync-dashboard/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output (OpenAPI spec)
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (repository root)

```text
backend/
├── MoodSync.Api/
│   ├── Program.cs           # Minimal API entry point
│   ├── Endpoints/           # API endpoint definitions
│   │   ├── TeamMemberEndpoints.cs
│   │   ├── GoalEndpoints.cs
│   │   └── MoodEndpoints.cs
│   ├── Models/              # Data models
│   │   ├── TeamMember.cs
│   │   ├── Goal.cs
│   │   └── Mood.cs
│   ├── Data/                # Database access
│   │   ├── DbInitializer.cs
│   │   └── DapperQueries.cs
│   └── MoodSync.Api.csproj
└── moodsync.db              # SQLite database file

frontend/
├── src/
│   ├── components/
│   │   ├── TeamMemberCard.vue
│   │   ├── GoalList.vue
│   │   ├── MoodSelector.vue
│   │   ├── AddGoalForm.vue
│   │   ├── UpdateMoodForm.vue
│   │   └── StatsPanel.vue
│   ├── composables/
│   │   ├── useTeamMembers.ts
│   │   ├── useGoals.ts
│   │   └── useMoods.ts
│   ├── types/
│   │   └── index.ts
│   ├── api/
│   │   └── client.ts
│   ├── App.vue
│   └── main.ts
├── index.html
├── package.json
├── vite.config.ts
├── tailwind.config.js
└── tsconfig.json
```

**Structure Decision**: Web application structure selected per constitution (frontend + backend detected). Backend uses .NET 8 Minimal API pattern for simplicity. Frontend uses Vue 3 Composition API with composables for state management.

## Complexity Tracking

> No violations - all principles satisfied with standard implementation patterns.

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| N/A | N/A | N/A |
