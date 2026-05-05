# Research: Team Daily Goal Tracker with Mood Sync

**Date**: 2025-12-02
**Branch**: `001-mood-sync-dashboard`

## Technology Decisions

### 1. Backend API Pattern

**Decision**: Use .NET 8 Minimal APIs (not Controllers)

**Rationale**:
- Minimal APIs reduce boilerplate for simple CRUD operations
- Fewer files and less ceremony aligns with Principle V (Simplicity)
- Native support in .NET 8 with improved performance
- Sufficient for 6-8 endpoints in this MVP

**Alternatives Considered**:
- MVC Controllers: Rejected - too much ceremony for simple API
- Fast Endpoints library: Rejected - unnecessary dependency

### 2. Database Access Pattern

**Decision**: Direct Dapper queries in endpoint handlers (no repository pattern)

**Rationale**:
- Constitution Principle V explicitly discourages repository patterns
- Simple queries don't benefit from abstraction
- Reduces file count and indirection
- Query logic visible at point of use

**Alternatives Considered**:
- Repository pattern: Rejected per constitution
- Entity Framework: Rejected per requirements.md constraint

### 3. Frontend State Management

**Decision**: Vue 3 Composables with reactive refs (no Pinia/Vuex)

**Rationale**:
- Single dashboard page doesn't need complex state management
- Composables provide sufficient encapsulation
- No additional dependencies required
- Aligns with Principle V (Simplicity)

**Alternatives Considered**:
- Pinia: Rejected - overkill for single-page app
- Vuex: Rejected - deprecated in favor of Pinia anyway

### 4. API Communication

**Decision**: Axios for HTTP client

**Rationale**:
- Well-established, lightweight HTTP client
- Better error handling than fetch API
- Interceptors available if needed for CORS or error handling
- TypeScript support built-in

**Alternatives Considered**:
- Fetch API: Rejected - requires more boilerplate for error handling
- ky: Rejected - less common, team familiarity concern

### 5. Mood Emoji Mapping

**Decision**: Use Unicode emojis directly, stored as enum string in database

**Rationale**:
- Simplest implementation - no image assets needed
- Universal rendering across modern browsers
- Easy to display and compare

**Emoji Mapping**:
| Mood | Emoji | Unicode |
|------|-------|---------|
| Happy | 😀 | U+1F600 |
| Content | 😊 | U+1F60A |
| Neutral | 😐 | U+1F610 |
| Sad | 😞 | U+1F61E |
| Stressed | 😤 | U+1F624 |

**Alternatives Considered**:
- Custom SVG icons: Rejected - unnecessary complexity
- Icon library (FontAwesome): Rejected - adds dependency

### 6. CORS Configuration

**Decision**: Enable CORS for localhost development only

**Rationale**:
- Frontend (Vite) runs on different port than backend
- Simple wildcard for localhost sufficient for local-only deployment
- No production CORS concerns per scope constraints

### 7. Database Seeding

**Decision**: Seed 5 sample team members on first run

**Rationale**:
- FR-010 requires pre-populated team members
- Automatic seeding on empty database provides consistent demo experience
- No manual setup required for users

**Sample Team Members**:
1. Alice Chen
2. Bob Martinez
3. Carol Johnson
4. David Kim
5. Eva Patel

All seeded with "Neutral" mood and zero goals.

## Resolved Clarifications

All technical context items from the plan have been resolved:
- ✅ Language/Version: C# .NET 8, TypeScript 5.x
- ✅ Dependencies: Defined per constitution
- ✅ Storage: SQLite with Dapper
- ✅ Testing: Manual (no automated tests per MVP scope)
- ✅ Platform: Desktop web, local development
- ✅ Performance: < 2s page load, < 500ms API

## Best Practices Applied

### .NET 8 Minimal API
- Group endpoints by resource (TeamMembers, Goals, Moods)
- Use extension methods for endpoint registration
- Return appropriate HTTP status codes
- Use records for DTOs

### Vue 3 Composition API
- Use `<script setup>` syntax
- Organize by feature in composables
- Type all props and emits
- Use computed properties for derived state

### DaisyUI Components
- Use semantic class names (btn, card, checkbox)
- Leverage built-in themes (light mode only per scope)
- Combine with Tailwind utilities for layout

### SQLite with Dapper
- Use parameterized queries always
- Initialize database on application start
- Store mood as TEXT (enum string)
- Use INTEGER PRIMARY KEY for auto-increment
