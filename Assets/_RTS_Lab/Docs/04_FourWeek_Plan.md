# RTS Production Lab — 4-Week Production Plan (04)

Team: **Lead** (you — code/architecture), **Modeler** (new to Unity production/Git), **Tech Artist** (new to clean prefab/scene architecture). Non-leads write **no code** — they author prefabs, SOs, scenes, materials, FEEL.

Cadence each week: short Monday kickoff → mid-week integration → Friday **Definition of Done (DoD)** review + perf/console check + merge to `main`.

---

## Week 0 — Half-day setup gate (do before Week 1 "real" work)
Because nothing is installed yet, front-load the environment so the team isn't blocked.
- Install **VContainer**; install **FEEL** (or confirm license — else proceed with `NullFeedbackService`).
- Confirm async lib (**UniTask** vs Unity `Awaitable`), SignalBus source, logging source (see `00 §2.3`).
- Create the `_RTS_Lab` folder structure + asmdefs (Package 0). `.gitignore` already in place ✅.
- Add `.gitattributes` with UnityYAMLMerge for `*.unity`/`*.prefab`; verify Force-Text serialization.
- Everyone clones, boots an empty `00_Bootstrap`, confirms no console errors.

---

## Week 1 — Foundation & first interactive unit
**Goal:** Boot additively, pan a camera, select and move one player capsule on one map.

**Systems/scripts:** `SignalBus`, `LogService`, DI scopes (`ProjectLifetimeScope`, `Camera/Ui/MapLifetimeScope`), `Bootstrapper`, `ISceneLoader`+`SceneLoaderService`, `IInputService`+`InputService`, `PlayerInputController`, `ICameraService`+`RtsCameraController`, `ISelectionService`+`SelectionService`, `SelectableComponent`, `UnitDefinition`, `UnitAuthoring`, `UnitController`, `TeamComponent`, `TeamColorApplier`, `UnitMovement` (+NavMesh), `MoveCommand`, `ICommandService`+`CommandService`, `IMapContext`+`MapContext`, `SpawnPointAuthoring`, `IPoolService`+`PoolService`, `DestinationMarker`.

**Prefabs/scenes:** 4 Global scenes (`00_Bootstrap`, `01_Global_UI` empty shell, `02_Global_Lighting`, `03_Global_Camera`); `10_Map_Arena_01` (plane + NavMesh + 1 player spawn); `Unit_Base` prefab; `Placeholder_Grey` + `Team0` materials; `VFX_MoveMarker` (no FEEL yet, plain).

**Who does what:**
- *Lead:* all scripts above, DI wiring, Bootstrap flow, base prefab composition.
- *Modeler:* build `10_Map_Arena_01` (plane, bake NavMesh, place spawn point), learn prefab-instance vs base, first Git branch/PR.
- *Tech artist:* Global lighting scene (light + URP volume), camera rig object, `Team0..Team3` materials.

**DoD:** From `00_Bootstrap`, global scenes + map load additively; WASD/scroll camera works with map bounds; left-click selects a player capsule (ring appears); right-click ground moves it via NavMesh with a pooled marker; zero console errors; boots clean on all three machines.

**Risks:** VContainer additive-scope parenting (`EnqueueParent`) is the trickiest bit → lead spikes it first. NavMesh bake confusion for modeler → pair once.

**Cut if behind:** drop box-selection (Week 2), drop pooling of markers (instantiate/destroy temporarily), single global scene instead of 4 (merge later).

---

## Week 2 — 4 teams, relations, capture, combat, basic AI, UI basics
**Goal:** Four teams with relations; box-select; capture a zone; units fight and die; one scripted AI contests a zone; HUD shows selection + objective.

**Systems/scripts:** `TeamId`, `TeamDefinition`, `TeamSetupDefinition`, `ITeamService`+`TeamService`, `ITeamRelationService`+`TeamRelationService`, `SelectionRules` (controllable-only), box selection (`BoxSelectionView`), `HealthComponent`(`IHealth`), `UnitAttack`(`IAttacker`), `AttackCommand`/`StopCommand`, `CaptureZoneAuthoring`+`CaptureZoneController`, `IObjectiveService`+`ObjectiveService`, `ObjectiveDefinition`, `IResourceService`+`ResourceService`, `TeamResourceState`, `SimpleTeamAiController`, UI: `HudRootView`, `SelectionPanelView`+`Presenter`, `ObjectiveTrackerView`+`Presenter`, `ResourceView`+`Presenter`, world `WorldHealthBarView`, `CaptureProgressView`, `WorldToScreenBinder`. Tests: relation/resource/objective/selection-rules.

**Prefabs/scenes:** `CaptureZone_Base`; `WorldHealthBar`, `CaptureProgress` world-UI prefabs; HUD prefab in `01_Global_UI`; team materials wired to `TeamDefinition`s (Team0 player, Team1/2 enemy AI, Team3 neutral); map updated with 4 spawns + 1–2 zones.

**Who does what:**
- *Lead:* teams/relations/services, combat, capture logic, objectives, AI, DI registration, tests.
- *Modeler:* place 4 team spawns + zones in the map; create `Unit_Scout`/`Unit_Grunt` variants + definitions; author `TeamDefinition` assets.
- *Tech artist:* HUD layout + world-space UI prefabs (visuals only, presenters wire them); tune team colors for readability.

**DoD:** Only player-team units selectable; box-select works; right-click enemy attacks (respecting relations), units lose health and die/despawn; a zone flips ownership by presence and updates its world bar; objective tracker reflects captures/kills; one AI team pushes a zone using the player command pipeline; EditMode tests green.

**Risks:** capture contest edge cases; AI spamming commands (throttle by interval); UI presenters accidentally holding gameplay logic → review against the "views are dumb" rule.

**Cut if behind:** single enemy AI team only; drop resources UI to a debug number; instant combat (no approach) if attack-move is fiddly.

---

## Week 3 — Buildings, spawning, pooling, FEEL, variants, second map, perf pass 1
**Goal:** Buildings produce units; FEEL feedback replaces placeholders through the abstraction; prefab-variant + nested-prefab workflow is taught; a second map loads/unloads cleanly.

**Systems/scripts:** `BuildingDefinition`, `BuildingAuthoring`, `BuildingController`, `UnitProducer`, `IBuildingFactory`+`BuildingFactory`, `IFeedbackService` (`FeelFeedbackService` + `FeedbackRouter` + `FeedbackDefinition`/`FeedbackLibrary`; keep `NullFeedbackService` for tests), full pooling for VFX/markers/(units), map transition polish in `SceneLoaderService`. Optional: `BuildingPlacementController`, `Projectile`, damage numbers.

**Prefabs/scenes:** `Building_Base` + `Building_Barracks` variant; VFX feedback prefabs for `SelectionConfirmed/MoveMarker/CaptureComplete/UnitDamaged/UnitDeath/BuildingPlaced`; nested `MMF_Player` host prefabs; `11_Map_Arena_02`.

**Who does what:**
- *Lead:* building/production/factory, FEEL adapter + router + pooling, transition flow, perf pass 1 (Profiler milestones).
- *Modeler:* `Building_*` variants + defs; build `11_Map_Arena_02`; practice nested-prefab edits (update health bar once, see it propagate).
- *Tech artist:* author all `FeedbackDefinition`s + FEEL prefabs; wire `FeedbackLibrary`; VFX sockets on base prefabs.

**DoD:** Barracks spawns units on interval per team; all six feedbacks play via `IFeedbackService`/`FeedbackRouter` with **no FEEL reference in Core/Runtime/UI** (verify by assembly); pooling shows ~0 steady-state instantiate spikes in Profiler; second map loads additively and the first unloads with no leaked objects/console errors; at least one prefab **variant** and one **nested prefab** demonstrated and documented.

**Risks:** FEEL import bloat/namespace surprises → keep it quarantined in `Integrations.Feel`; pooling reset bugs (stale state on reuse) → `IPoolable.OnDespawned`.

**Cut if behind:** drop building placement ghost (buildings pre-placed in scene); drop projectiles; one FEEL feedback minimum (selection) with rest as Null.

---

## Week 4 — Polish, optimization, build, docs, handoff
**Goal:** A stable, documented, buildable vertical slice + a team that can extend it.

**Systems/scripts:** debug suite (`TeamDebugger`, `SelectionDebugger`, `CommandDebugger`, `SceneControlPanel`, `SpawnDebugPanel`, `CaptureZoneDebugView`, `FpsOverlay`, `MapGizmos`), optimization pass 2, prefab override cleanup, optional `12_Map_Arena_03`, optional editor tools.

**Deliverables:**
- **Build**: standalone player boots to a playable map.
- **Docs**: this set finalized + a short `README` quick-start; the authoring recipes verified by having a non-lead follow them unaided.
- **Git cleanup**: prune branches, ensure meta/GUID hygiene, `.gitattributes` merge config committed.
- **Prefab override cleanup**: no stray structural overrides; variants/nesting intentional.
- **Final production review** against SOLID/perf/decoupling checklists.
- **Team handoff checklist** (below).

**Who does what:**
- *Lead:* debug tools, optimization, build pipeline, final review.
- *Modeler:* optional third map; run the "create a new unit/map" recipes solo as the doc acceptance test.
- *Tech artist:* feedback/UI polish; run the "create a new FEEL feedback" recipe solo.

**DoD:** builds and runs; boots clean; two maps (three optional) transition cleanly; a non-lead successfully adds a new unit **and** a new map with **no code and no lead help**; Profiler steady-state within targets; docs merged.

**Risks:** scope creep into "real game" — hold the line on placeholder policy; leaving optimization to the end — do incremental passes W3/W4.

**Cut if behind:** third map, editor tooling, projectiles, damage numbers, building placement ghost, control groups, formations — all explicitly optional.

---

## Team Handoff Checklist (end of Week 4)
- [ ] Fresh clone boots from `00_Bootstrap` with zero console errors on a clean machine.
- [ ] `.gitignore` + `.gitattributes` (UnityYAMLMerge) committed; no `Library/`-style noise.
- [ ] All asmdef dependency arrows match `00 §3`; Core references no FEEL (grep proves it).
- [ ] Every author-facing SO/prefab has a recipe in `03_Workflows §3`, each verified by a non-lead.
- [ ] Debug panel can load every map and spawn every unit/building.
- [ ] Profiler: ~0 GC alloc/frame steady state; agent count within cap; draw calls batched.
- [ ] A non-programmer added a unit + a map with no code during acceptance.
- [ ] `Docs/` reflects the shipped architecture (no drift).

---

## What each interface buys the learner (teaching map)
| Concept | Where they see it | "Aha" |
|---|---|---|
| DI / inversion of control | services just *appear* in constructors | no `Find`, no singletons |
| SRP / composition | unit = many small components | swap one capability without touching others |
| OCP via data | new unit = new SO + variant | extend without editing code |
| Interface segregation | `IHealth`, `ISelectable`… tiny | no god-manager |
| Adapter pattern | FEEL behind `IFeedbackService` | replace a vendor in one assembly |
| Additive scenes + scoped DI | map load/unload disposes `MapLifetimeScope` | clean lifetimes, no leaks |
| Pooling | markers/VFX reused | GC discipline is visible in Profiler |
| Event-driven arch | SignalBus signals | decoupled producers/consumers |
