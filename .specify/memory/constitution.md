<!--
Sync Impact Report
==================
Version change: 0.0.0 → 1.0.0 (Initial creation)
Modified principles: N/A (new constitution)
Added sections:
  - Core Principles (5 principles for full-stack MVP development)
  - Technical Stack section
  - Development Workflow section
  - Governance section
Removed sections: N/A
Templates validated:
  ✅ plan-template.md - Constitution Check section compatible
  ✅ spec-template.md - User stories/requirements align with simplicity principle
  ✅ tasks-template.md - Phase structure compatible with workflow
Follow-up TODOs: None
-->

# MoodSync Constitution

## Core Principles

### I. MVP-First Development

Every feature MUST deliver working end-to-end functionality before refinement.
- Implement the simplest solution that satisfies requirements
- Avoid premature optimization or over-engineering
- Each user story MUST be independently testable and deployable
- Scope strictly limited to requirements.md - no feature creep

**Rationale**: 45-minute constraint demands ruthless prioritization of working software over perfect software.

### II. Full-Stack Vertical Slices

Features MUST be implemented as complete vertical slices (database → API → UI).
- Each slice delivers user-visible value
- Backend and frontend work MUST progress together, not sequentially
- API contracts defined before implementation
- No orphaned backend endpoints or disconnected UI components

**Rationale**: Vertical slices ensure continuous integration and early detection of integration issues.

### III. Explicit Technology Constraints

Technology choices are fixed per requirements.md and MUST NOT be substituted.
- Frontend: Vue 3 + TypeScript + Composition API + DaisyUI (Tailwind)
- Backend: .NET 8 Web API + Dapper ORM
- Database: SQLite (preferred) or SQL Server via Docker
- No additional frameworks, ORMs, or libraries without explicit justification

**Rationale**: Constraint adherence prevents scope creep and ensures consistent architecture.

### IV. Out-of-Scope Enforcement

Features explicitly marked out-of-scope in requirements.md MUST NOT be implemented.
- No authentication/login systems
- No multi-day history or analytics
- No notifications or admin controls
- No mobile responsiveness or dark mode
- Violations require immediate removal

**Rationale**: Time constraint makes scope discipline non-negotiable.

### V. Simplicity Over Abstraction

Prefer direct, readable code over clever abstractions.
- Avoid repository patterns unless complexity demands it
- Inline simple logic rather than creating utility functions
- Minimal folder nesting - flat structures preferred
- Comments only where logic is non-obvious

**Rationale**: Maintainability in a time-constrained project requires low cognitive overhead.

## Technical Stack

| Layer | Technology | Notes |
|-------|------------|-------|
| Frontend Framework | Vue 3 | Composition API with `<script setup>` |
| Frontend Language | TypeScript | Strict mode enabled |
| UI Components | DaisyUI | Tailwind-based component library |
| Backend Framework | .NET 8 | Minimal API or Controllers |
| Data Access | Dapper | Direct SQL, no Entity Framework |
| Database | SQLite | Zero-config local file storage |
| API Style | REST | JSON payloads |

## Development Workflow

### Implementation Order

1. **Database schema** - Define SQLite tables first
2. **API contracts** - Document endpoints before coding
3. **Backend implementation** - Dapper queries and API endpoints
4. **Frontend implementation** - Vue components consuming API
5. **Integration verification** - Test complete vertical slices

### Quality Gates

- Each API endpoint MUST have a corresponding frontend consumer
- Each database table MUST be used by at least one API endpoint
- Frontend MUST handle API error states gracefully
- All TypeScript code MUST pass strict mode compilation

### File Organization

```
backend/
├── Controllers/ or Endpoints/
├── Models/
├── Data/
└── Program.cs

frontend/
├── src/
│   ├── components/
│   ├── composables/
│   ├── types/
│   └── App.vue
└── package.json
```

## Governance

- This constitution supersedes conflicting guidance in other documents
- Amendments require updating this file and incrementing the version
- All implementation decisions MUST reference applicable principles
- Scope additions require explicit user approval and constitution amendment

**Version**: 1.0.0 | **Ratified**: 2025-12-02 | **Last Amended**: 2025-12-02
