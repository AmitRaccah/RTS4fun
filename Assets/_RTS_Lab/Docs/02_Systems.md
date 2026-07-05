# RTS Production Lab — Systems Design (02)

Minimal-but-correct designs for each system. Everything uses primitives + team colors. Nothing here couples to FEEL directly — feedback is triggered by signals or `IFeedbackService`.

---

## 1. Input (`IInputService`)
Wraps the existing `InputSystem_Actions` asset. Reads devices, emits **high-level intents** — never raw input leaks into gameplay.

Intents (C# events on `IInputService`):
- `Select(screenPos)` — left click
- `BoxSelect(startScreen, endScreen)` — left drag
- `ContextCommand(screenPos, queue)` — right click (`queue` = Shift held)
- `ClearSelection()` — Escape
- `AssignControlGroup(n)` / `RecallControlGroup(n)` — Ctrl+number / number (optional)
- `PanInput(Vector2)`, `ZoomInput(float)` — WASD + scroll each frame
- Debug intents (in Debug asmdef only): switch map, cycle active team

`PlayerInputController` (an `ITickable`) subscribes and calls `ISelectionService` / `ICommandService` / `ICameraService`. This is the single place raw input becomes gameplay action.

## 2. Camera (`ICameraService` / `RtsCameraController`)
Top-down/isometric rig, one instance in `03_Global_Camera`.
- WASD pan; optional mouse **edge pan**; optional **middle-mouse drag**; **scroll zoom** (clamped `zoomMin/Max`).
- **Bounds per map**: `ICameraService.SetBounds(Bounds)` called on `MapLoadedSignal` from `MapDefinition.cameraBounds`.
- **Smoothing**: `Vector3.SmoothDamp` on a target position; no cinematics.
- Provides `ScreenPointToGroundRay(screenPos)` used by selection/commands (raycast to a ground plane/NavMesh) — the shared "where did the player click in the world" service.

## 3. Selection (`ISelectionService`)
- `SelectableComponent : ISelectable` on each unit; toggles a `SelectionRingView` (flat colored ring under the capsule).
- **Team rule (SOLID/OCP via data):** `SelectionRules.CanSelect(selectable, controllingTeam)` returns true only for `isPlayerControlled` team units. Selecting an enemy shows info but doesn't add to the command set.
- **Single**: raycast at click → if selectable & controllable → replace selection (Shift = add/toggle).
- **Box**: project candidate units to screen space, test against the drag rect (avoid physics overlap allocations — iterate the registered-units list, not a scene query).
- Fires `SelectionChangedSignal`; the UI presenter and FeedbackRouter react. Selection feedback (`SelectionConfirmed`) is signal-driven.

## 4. Movement (NavMesh)
- `UnitMovement : IMovable` wraps `NavMeshAgent`. NavMesh is baked per map via **NavMeshSurface** (AI Navigation 2.0.9) on the terrain plane.
- `MoveCommand.Execute(unit)` → `agent.SetDestination`. `StopCommand` → `agent.ResetPath`.
- **Command queue** (optional): `UnitCommandReceiver` holds a small queue; on arrival, pop next. Default = immediate replace unless Shift-queued.
- **Destination marker**: pooled `DestinationMarker` at the target; `MoveMarker` feedback via `IFeedbackService`.
- **Formation** (optional, only if cheap): spread N destinations on a grid around the target point.
- **Map bounds**: destinations clamped to NavMesh; agents can't leave baked area.
- **Perf guard**: cap concurrent agents for the prototype (see `03_Workflows §Performance`).

## 5. Units
Composition, not inheritance — `UnitController` is a thin holder; each capability is its own component (SRP):

```
Unit (capsule prefab)
 ├─ UnitController         (composition root; caches sibling components)
 ├─ TeamComponent          (ITeamMember)
 ├─ HealthComponent        (IHealth)  -> fires UnitDamaged/UnitDied
 ├─ UnitMovement           (IMovable) -> NavMeshAgent
 ├─ SelectableComponent    (ISelectable) -> SelectionRingView
 ├─ UnitCommandReceiver    (ICommandReceiver)
 ├─ UnitAttack             (IAttacker, optional)
 ├─ TeamColorApplier       (color from TeamDefinition)
 └─ WorldHealthBarView     (world-space UI child)
```
- `UnitDefinition` (SO) supplies stats; `UnitAuthoring` supplies which definition + initial team.
- **Spawn**: `IUnitFactory` instantiates the def's prefab through DI (`IObjectResolver.Instantiate`), sets team, applies color, pulls from pool.
- **Death**: `HealthComponent` fires `UnitDiedSignal` → controller releases to pool (`IPoolService`) → FeedbackRouter plays `UnitDeath`.

## 6. Buildings (Week 3)
```
Building (cube prefab)
 ├─ BuildingController (composition root)
 ├─ TeamComponent / TeamColorApplier
 ├─ HealthComponent
 ├─ UnitProducer      (spawns producesUnit every interval at spawnPoint)
 └─ WorldHealthBarView
```
- `BuildingDefinition` supplies stats + `producesUnit` + interval; `BuildingAuthoring` supplies team + spawn transform.
- **Construction ghost** (optional): `BuildingPlacementController` shows a translucent ghost following the cursor on the ground plane, grid-snapped; confirm → `IBuildingFactory.Create`; `BuildingPlaced` feedback.

## 7. Combat (very simple)
- `UnitAttack : IAttacker`: `CanAttack` (cooldown elapsed) + in `Range` + relation is `Enemy` (via `ITeamRelationService`). On attack → `target.ApplyDamage(damage, self)`; reset cooldown.
- No projectile by default (instant). **Optional** pooled `Projectile` if we want travel time.
- Damage/death flow entirely through `IHealth` + signals → objectives, UI, feedback all react without combat knowing about them (OCP).
- **No balancing**: fixed values in `UnitDefinition`.

## 8. Capture Zones
- `CaptureZoneAuthoring`: `owningTeam`, `radius`, `captureSeconds`. Trigger collider = radius.
- `CaptureZoneController`:
  - Track units inside (`OnTriggerEnter/Exit`, filtered to `ITeamMember`).
  - If exactly one team present and it isn't the owner → advance `progress` toward that team; if contested (2+ teams) → hold/decay.
  - `progress` reaching 1 → flip `owningTeam`, recolor the zone marker, fire `ZoneCapturedSignal`.
  - Fire `ZoneCaptureProgressSignal` for the world-space `CaptureProgressView`.
- `ObjectiveService` and `ResourceService` listen; `CaptureComplete` feedback via signal.

## 9. Resources (placeholder)
- `TeamResourceState` per team; `IResourceService.Add/Spend/Get(TeamId)`.
- Starting value from `TeamDefinition.startingResources`.
- **Optional** hook: capturing a zone grants passive resources; unit/building `cost` spends them. Fires `ResourcesChangedSignal` → `ResourcePresenter`.
- **No** workers/gathering (future module seam only).

## 10. Objectives
- `ObjectiveDefinition` (SO) types: `CaptureZones(n)`, `SpawnUnits(n)`, `DestroyEnemies(n)`, `Survive(seconds)` (optional).
- `ObjectiveService` loads the active map's objectives (from `MapDefinition`), subscribes to `ZoneCaptured/UnitSpawned/UnitDied` + a timer, updates progress (`ObjectiveUpdatedSignal`), evaluates win/lose (`GameEndedSignal`).
- `ObjectivePresenter` → `ObjectiveTrackerView`.

## 11. AI (minimal, scripted)
- **Built as `AiDirector`** — a single `ITickable` director registered in `ProjectLifetimeScope` that drives *every* non-player team (any `TeamDefinition` with `Is Player Controlled` off; no per-team controller). It reads `IUnitRegistry` + `ICaptureZoneRegistry` and issues world-space commands through `ICommandReceiver` — the same pipeline the player uses, so it needs no camera and runs headless.
- Behavior loop (interval-driven, not per-frame heavy):
  1. Ensure production: its building's `UnitProducer` already spawns; AI just directs output.
  2. Gather its idle units (from `UnitSpawnedSignal` bookkeeping), send them toward the nearest non-owned capture zone **using `ICommandService`/`ICommandReceiver`** (same pipeline as the player).
  3. If an enemy is in range, issue `AttackCommand`.
- **No pathfinding AI, no planner.** Tuning optionally from `AiProfileDefinition`.

## 12. UI Architecture
- **Views** (`RTSLab.UI`): MonoBehaviours with serialized widget refs + simple setter methods. No logic, no gameplay lookups.
- **Presenters**: plain C# (`IInitializable`/`IStartable`) that subscribe to signals and read services, then push view-models into views. Disposed → unsubscribe.
- **World-space UI** (health bars, capture progress): prefab children; `WorldToScreenBinder` (or a world-space canvas) positions them; batched updates, pooled damage numbers (optional).
- **Screens/panels**: HUD root, selection panel, resource view (current or 4-team), objective tracker, debug/team panel.
- Data flow is strictly **signal → presenter → view**. UI never reaches into gameplay; gameplay never reaches into UI.

## 13. Object Pooling (`IPoolService`)
Wraps `UnityEngine.Pool.ObjectPool<T>`, keyed by prefab. Pool: VFX/`MMF_Player` feedback instances, `DestinationMarker`, damage numbers (optional), `Projectile` (if used), and optionally units. `IPoolable.OnSpawned/OnDespawned` for reset. Factories and `FeelFeedbackService` are the main consumers.

---

### Cross-cutting: how a right-click becomes an attack (end-to-end trace)
1. `InputService` emits `ContextCommand(screenPos, queue=false)`.
2. `PlayerInputController` forwards to `ICommandService`.
3. `CommandService` raycasts via `ICameraService.ScreenPointToGroundRay`; hit is an enemy `ITeamMember`.
4. Relation check: `ITeamRelationService.Relation(player, hitTeam) == Enemy`.
5. For each selected `ICommandReceiver`: issue `AttackCommand(target)`; fire `CommandIssuedSignal`.
6. `UnitAttack` closes range (via `MoveCommand` fallback), then `ApplyDamage`.
7. `HealthComponent` fires `UnitDamagedSignal` → `FeedbackRouter` plays `UnitDamaged`, health bar updates.
8. On death: `UnitDiedSignal` → pool release + `ObjectiveService` increments "destroy enemies".

No class in that chain references FEEL, UI, or a concrete sibling type outside its interface.
