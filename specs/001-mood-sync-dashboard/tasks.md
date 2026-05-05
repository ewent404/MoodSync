# Tasks: Team Daily Goal Tracker with Mood Sync

**Input**: Design documents from `/specs/001-mood-sync-dashboard/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/openapi.yaml

**Tests**: No automated tests per plan.md (manual integration testing only)

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3, US4)
- Include exact file paths in descriptions

## Path Conventions

- **Web app**: `backend/MoodSync.Api/`, `frontend/src/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [x] T001 Create backend project structure: `backend/MoodSync.Api/` with Endpoints/, Models/, Data/ folders
- [x] T002 Initialize .NET 8 project with dependencies (Dapper, Microsoft.Data.Sqlite) in `backend/MoodSync.Api/MoodSync.Api.csproj`
- [x] T003 [P] Create frontend project structure using Vite + Vue 3 + TypeScript in `frontend/`
- [x] T004 [P] Configure Tailwind CSS and DaisyUI in `frontend/tailwind.config.js` and `frontend/postcss.config.js`
- [x] T005 [P] Configure TypeScript strict mode in `frontend/tsconfig.json`
- [x] T006 [P] Configure Vite with proxy for API calls in `frontend/vite.config.ts`

**Checkpoint**: Both backend and frontend projects created and configured

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [x] T007 Create Mood enum in `backend/MoodSync.Api/Models/Mood.cs`
- [x] T008 [P] Create TeamMember model in `backend/MoodSync.Api/Models/TeamMember.cs`
- [x] T009 [P] Create Goal model in `backend/MoodSync.Api/Models/Goal.cs`
- [x] T010 [P] Create DTO records (TeamMemberDto, GoalDto, TeamStatsDto, CreateGoalRequest, UpdateMoodRequest) in `backend/MoodSync.Api/Models/Dtos.cs`
- [x] T011 Create SQLite database initializer with schema and seed data in `backend/MoodSync.Api/Data/DbInitializer.cs`
- [x] T012 Create Dapper query helpers in `backend/MoodSync.Api/Data/DapperQueries.cs`
- [x] T013 Configure CORS and database connection in `backend/MoodSync.Api/Program.cs`
- [x] T014 [P] Create TypeScript types (Mood, TeamMember, Goal, TeamMemberWithGoals, TeamStats) in `frontend/src/types/index.ts`
- [x] T015 [P] Create Axios API client with base configuration in `frontend/src/api/client.ts`

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - View Team Dashboard (Priority: P1) 🎯 MVP

**Goal**: Display all team members as cards showing name, mood emoji, goals list, and completion count

**Independent Test**: Load dashboard → See 5 team member cards with names, neutral emoji, and "0/0" goals

### Implementation for User Story 1

- [x] T016 [US1] Implement GET /api/team-members endpoint in `backend/MoodSync.Api/Endpoints/TeamMemberEndpoints.cs`
- [x] T017 [US1] Implement GET /api/team-members/{id} endpoint in `backend/MoodSync.Api/Endpoints/TeamMemberEndpoints.cs`
- [x] T018 [US1] Register TeamMember endpoints in `backend/MoodSync.Api/Program.cs`
- [x] T019 [US1] Create useTeamMembers composable with fetchAll() in `frontend/src/composables/useTeamMembers.ts`
- [x] T020 [US1] Create GoalList component displaying goals with checkboxes in `frontend/src/components/GoalList.vue`
- [x] T021 [US1] Create TeamMemberCard component with name, mood emoji, goals, completion count in `frontend/src/components/TeamMemberCard.vue`
- [x] T022 [US1] Update App.vue to fetch and display team member cards in a grid in `frontend/src/App.vue`
- [x] T023 [US1] Add loading and error states to App.vue in `frontend/src/App.vue`

**Checkpoint**: Dashboard displays all 5 team members with neutral mood and "0/0" goals

---

## Phase 4: User Story 2 - Add and Complete Goals (Priority: P2)

**Goal**: Allow users to add goals for team members and mark them complete

**Independent Test**: Add goal via form → See goal on card → Click checkbox → Completion count updates

### Implementation for User Story 2

- [x] T024 [US2] Implement POST /api/goals endpoint with validation in `backend/MoodSync.Api/Endpoints/GoalEndpoints.cs`
- [x] T025 [US2] Implement PUT /api/goals/{id}/complete endpoint in `backend/MoodSync.Api/Endpoints/GoalEndpoints.cs`
- [x] T026 [US2] Register Goal endpoints in `backend/MoodSync.Api/Program.cs`
- [x] T027 [US2] Create useGoals composable with addGoal() and completeGoal() in `frontend/src/composables/useGoals.ts`
- [x] T028 [US2] Create AddGoalForm component with team member dropdown and description input in `frontend/src/components/AddGoalForm.vue`
- [x] T029 [US2] Add goal completion checkbox handler to GoalList component in `frontend/src/components/GoalList.vue`
- [x] T030 [US2] Integrate AddGoalForm into App.vue and wire up refresh in `frontend/src/App.vue`
- [x] T031 [US2] Add form validation (non-empty description, max 200 chars) in `frontend/src/components/AddGoalForm.vue`

**Checkpoint**: Can add goals and mark them complete, completion count updates correctly

---

## Phase 5: User Story 3 - Update Team Member Mood (Priority: P3)

**Goal**: Allow users to update any team member's current mood

**Independent Test**: Select team member → Click mood emoji → Card updates with new emoji

### Implementation for User Story 3

- [x] T032 [US3] Implement PUT /api/moods endpoint with validation in `backend/MoodSync.Api/Endpoints/MoodEndpoints.cs`
- [x] T033 [US3] Register Mood endpoints in `backend/MoodSync.Api/Program.cs`
- [x] T034 [US3] Create useMoods composable with updateMood() in `frontend/src/composables/useMoods.ts`
- [x] T035 [US3] Create MoodSelector component with 5 emoji buttons in `frontend/src/components/MoodSelector.vue`
- [x] T036 [US3] Create UpdateMoodForm component with team member dropdown and MoodSelector in `frontend/src/components/UpdateMoodForm.vue`
- [x] T037 [US3] Integrate UpdateMoodForm into App.vue and wire up refresh in `frontend/src/App.vue`

**Checkpoint**: Can update any team member's mood, card displays updated emoji

---

## Phase 6: User Story 4 - View Team Statistics (Priority: P4)

**Goal**: Display team completion percentage and mood distribution

**Independent Test**: View stats panel → Shows correct completion % and mood counts

### Implementation for User Story 4

- [x] T038 [US4] Implement GET /api/stats endpoint with aggregation logic in `backend/MoodSync.Api/Endpoints/StatsEndpoints.cs`
- [x] T039 [US4] Register Stats endpoints in `backend/MoodSync.Api/Program.cs`
- [x] T040 [US4] Create StatsPanel component showing completion % and mood counts in `frontend/src/components/StatsPanel.vue`
- [x] T041 [US4] Integrate StatsPanel into App.vue with auto-refresh on data changes in `frontend/src/App.vue`

**Checkpoint**: Stats panel shows accurate completion percentage and mood distribution

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [x] T042 Add empty state handling ("No team members found") in `frontend/src/App.vue`
- [x] T043 Add goal description truncation at 100 chars in `frontend/src/components/GoalList.vue`
- [x] T044 [P] Style all components with DaisyUI classes (btn, card, checkbox, dropdown) across `frontend/src/components/`
- [x] T045 [P] Add error toast notifications for API failures in `frontend/src/App.vue`
- [x] T046 Validate quickstart.md instructions work end-to-end
- [x] T047 Final code cleanup and remove any console.log statements

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3-6)**: All depend on Foundational phase completion
  - US1 (View Dashboard) must complete before US2-US4 can be fully tested
  - US2-US4 can be implemented in parallel but US1 provides the base UI
- **Polish (Phase 7)**: Depends on all user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - Provides base dashboard UI
- **User Story 2 (P2)**: Requires US1 complete (needs cards to display goals)
- **User Story 3 (P3)**: Requires US1 complete (needs cards to display moods)
- **User Story 4 (P4)**: Requires US1 complete (stats panel shown on dashboard)

### Within Each User Story

- Backend endpoints before frontend composables
- Composables before components
- Components before App.vue integration

### Parallel Opportunities

- T003, T004, T005, T006 can run in parallel (frontend setup)
- T008, T009, T010 can run in parallel (C# models)
- T014, T015 can run in parallel (TypeScript setup)
- T044, T045 can run in parallel (styling and error handling)

---

## Parallel Example: Phase 2 Foundational

```bash
# Launch all C# models together:
Task: "Create TeamMember model in backend/MoodSync.Api/Models/TeamMember.cs"
Task: "Create Goal model in backend/MoodSync.Api/Models/Goal.cs"
Task: "Create DTO records in backend/MoodSync.Api/Models/Dtos.cs"

# Launch all TypeScript setup together:
Task: "Create TypeScript types in frontend/src/types/index.ts"
Task: "Create Axios API client in frontend/src/api/client.ts"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Dashboard shows 5 team member cards
5. Demo-ready with view-only functionality

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Demo (view dashboard)
3. Add User Story 2 → Test independently → Demo (add/complete goals)
4. Add User Story 3 → Test independently → Demo (update moods)
5. Add User Story 4 → Test independently → Demo (view stats)
6. Each story adds value without breaking previous stories

### Single Developer Strategy (Recommended for 45-min constraint)

1. Complete Setup (T001-T006) sequentially
2. Complete Foundational (T007-T015) with parallel opportunities
3. Complete US1 (T016-T023) - validates full stack works
4. Complete US2 (T024-T031) - adds interactivity
5. Complete US3 (T032-T037) - adds mood feature
6. Complete US4 (T038-T041) - adds stats
7. Polish (T042-T047) if time permits

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- Commit after each phase or logical group
- Stop at any checkpoint to validate story independently
- No automated tests per plan.md - use manual testing via curl and browser
