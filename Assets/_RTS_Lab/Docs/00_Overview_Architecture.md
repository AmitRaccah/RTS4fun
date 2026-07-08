# RTS Production Lab — Architecture & Design (00)

> Educational vertical slice for teaching production-level Unity workflow to a 3-person team.
> Unity **6000.3.3f1** · URP 17.3 · Input System 1.17 · AI Navigation 2.0.9 · C# 9.
> House standard: **VContainer + SignalBus**, nullable-enabled, throw-don't-log, third-party behind adapters.

This document set:

| Doc | Contents |
|-----|----------|
| `00_Overview_Architecture.md` | Project definition, tech stack, assemblies, folders, scenes, DI, FEEL, data-driven rules |
| `01_Script_Manifest.md` | Every script: type, path, responsibility, inspector fields, DI deps, events, scope |
| `02_Systems.md` | Input, camera, selection, movement, units, buildings, combat, capture, resources, objectives, AI, UI, pooling |
| `03_Workflows.md` | Git workflow, prefab rules, non-programmer authoring workflows, performance, debug tools |
| `Team_Tasks.md` | **The task list** — every Unity authoring task split by role (Tech Artist / Modeler / Lead), JIRA-ready |

---

## 1. Project Definition

### 1.1 What this IS
An **RTS Production Lab**: a deliberately small, architecturally *correct* real-time-strategy sandbox whose real product is **the workflow and the architecture**, not the game. Everything is built from **placeholder primitives** (cubes = buildings, capsules = units, planes = terrain, flat colors = team identity). The value is that a beginner can add a new unit, a new map, or a new capture zone **without writing code and without breaking anyone else's work**.

It teaches, through a working slice:
- Additive multi-scene architecture with clean scene ownership
- Dependency Injection (VContainer) kept invisible to non-programmers
- SOLID service boundaries and assembly-definition dependency direction
- Data-driven authoring via ScriptableObjects + Inspector authoring components
- Prefabs → nested prefabs → prefab variants
- Object pooling, event-driven (SignalBus) communication, performance discipline
- Third-party integration (FEEL) behind an abstraction so core code never touches it
- A Git workflow that survives 3 people editing Unity YAML

### 1.2 What this is NOT
- Not a commercial game, not a full RTS, not StarCraft/AoE.
- No deep economy, no worker/gathering loop, no tech tree.
- No multiplayer, no netcode.
- No save system (only a **placeholder `ISaveService` interface** if we want the seam).
- No fog of war (listed only as an *optional future module* seam).
- No combat balancing, no animation graphs, no real art, no cinematics.
- No procedural generation.

### 1.3 The 4-week vertical slice (Definition of Done for the whole project)
A player can:
1. Boot from `00_Bootstrap`, which additively loads global scenes + one map.
2. Pan/zoom an RTS camera over a plane arena.
3. Left-click and box-select **only their own (player-controlled) team** units (capsules).
4. Right-click to issue a context command: ground = move (NavMesh), enemy = attack, capture zone = move-to-capture.
5. See units take damage, die, and despawn to a pool, with FEEL feedback.
6. Capture zones flip ownership by team color and drive an objective.
7. Watch 1–2 scripted AI teams produce units from a building (cube) and contest zones.
8. Read a HUD: selection panel, per-team resource placeholder, objective tracker, world-space health/capture bars.
9. Switch to a second map additively without leaking objects or references.
10. Use debug tools to spawn units, flip teams, and load/unload maps.

### 1.4 Deliberately excluded (write these as seams, not features)
`ISaveService`, `IFogOfWarService`, `IResourceService` gathering, `AbilityDefinition` execution, formation movement, minimap — all either interfaces-only or optional modules noted in the manifest so the architecture *shows the seam* without spending the budget.

---

## 2. Tech Stack & Packages

### 2.1 Already installed (verified in `Packages/manifest.json`)
- `com.unity.inputsystem` 1.17.0 — RTS input (already an `InputSystem_Actions.inputactions` exists in Assets)
- `com.unity.ai.navigation` 2.0.9 — **NavMeshSurface** component workflow (bake per map scene)
- `com.unity.render-pipelines.universal` 17.3.0 — URP
- `com.unity.test-framework` 1.6.0 — EditMode tests for domain logic

### 2.2 Must be installed (Week 1, gated task)
| Package | Purpose | Install route |
|---|---|---|
| **VContainer** (`jp.hadashikick.vcontainer`) | DI framework | OpenUPM or Git URL in Package Manager |
| **More Mountains FEEL** | Feedback/VFX/SFX | Asset Store import (license required — confirm availability) |

### 2.3 Decisions to confirm before code-gen (see chat)
| Concern | Recommended default | Alternative |
|---|---|---|
| Async (scene loading) | **UniTask** (studio standard) | Unity 6 `Awaitable` (zero extra dependency) |
| Event bus | **Lightweight in-project `SignalBus`** mirroring studio API | Studio's SignalBus package if available |
| Logging | **In-project `ILogService`** wrapper injected via DI | `TheOne.Logging` package if available |

Rationale: an educational repo benefits from **fewer external dependencies** and **readable in-repo implementations** of SignalBus/logging (they double as teaching artifacts), while keeping the *exact* studio API shape so code stays idiomatic and swappable.

### 2.4 A NullFeedbackService ships from day one
`IFeedbackService` has a **`NullFeedbackService`** implementation so the entire project compiles and runs **before FEEL is installed**. FEEL becomes a drop-in adapter in Week 3. This is both good architecture and de-risks the FEEL license dependency.

---

## 3. Assembly Definition Boundaries

Assemblies are a first-class teaching tool: they make the **dependency arrows physical** and compiler-enforced. A junior literally cannot make core gameplay reference FEEL if the asmdef doesn't allow it.

```
RTSLab.Core            (domain: ids, definitions-as-SO, interfaces, signals, runtime state)  -> [UnityEngine only, minimal]
RTSLab.Runtime         (MonoBehaviours, services impl, factories, pooling, systems)          -> Core
RTSLab.UI              (views + presenters)                                                  -> Core
RTSLab.Integrations.Feel (FEEL adapter — the ONLY assembly referencing MoreMountains)         -> Core (+ FEEL)
RTSLab.DI              (LifetimeScopes / installers — the composition root)                    -> Core, Runtime, UI, Integrations.Feel
RTSLab.Debug           (debug overlays, gizmos, dev panels)                                    -> Core, Runtime
RTSLab.Editor          (custom inspectors, menu tools) [Editor-only]                           -> Core, Runtime, UI
RTSLab.Tests.EditMode  (domain unit tests) [Test asmdef]                                       -> Core (+ Runtime)
```

**Dependency direction (must never reverse):**

```
                 Core  (knows nobody)
                /  |  \        \
         Runtime  UI  Integrations.Feel
                \  |   /
                  DI  (composition root — allowed to see everything)
```

Key rules the assemblies enforce:
- **Core references no gameplay implementation and no third-party SDK.** It defines *what*, never *how*.
- **Runtime and UI depend only on Core** — they talk to each other only through Core interfaces + SignalBus signals, never direct references.
- **Only `Integrations.Feel` references FEEL.** Replace FEEL → replace one assembly.
- **Only `DI` references everything** — it is the composition root and the one place allowed to know concrete types.

---

## 4. Folder Structure (`Assets/_RTS_Lab/`)

Leading underscore keeps our root sorted to the top, above imported assets (FEEL, etc.).

```
Assets/_RTS_Lab/
  Art/
    Placeholder/            # primitive meshes if any custom; mostly Unity built-ins
  Materials/                # Team0..Team3 + shared placeholder mats (reused, not per-object)
  Prefabs/
    Core/                   # Bootstrap root, LifetimeScope hosts, service hosts
    Units/                  # unit base prefab + variants
    Buildings/              # building base prefab + variants
    UI/                     # HUD, panels, screen-space UI prefabs
    VFX/                    # pooled feedback/marker prefabs (MMF_Player hosts live here)
    Map/                    # spawn point, capture zone, map context, terrain kit
  Scenes/
    Global/                 # 00_Bootstrap, 01_Global_UI, 02_Global_Lighting, 03_Global_Camera
    Maps/                   # 10_Map_Arena_01, 11_Map_Arena_02, 12_Map_Arena_03
  ScriptableObjects/
    Teams/                  # TeamDefinition assets, TeamSetupDefinition
    Units/                  # UnitDefinition assets
    Buildings/              # BuildingDefinition assets
    Objectives/             # ObjectiveDefinition assets
    Maps/                   # MapDefinition assets
    Feedback/               # FeedbackDefinition assets + FeedbackLibrary
  Scripts/
    Core/                   # asmdef: RTSLab.Core
      Teams/  Definitions/  Interfaces/  Signals/  Commands/  Model/
    DI/                     # asmdef: RTSLab.DI
    SceneManagement/        # (impl lives in Runtime; interfaces in Core)
    Teams/                  # TeamService, TeamRelationService, TeamColorApplier
    Input/                  # InputService, PlayerInputController
    Selection/              # SelectionService, SelectableComponent, BoxSelectionView
    Commands/               # command implementations, CommandService
    Units/                  # authoring, controller, components
    Buildings/              # authoring, controller, producer, placement
    Combat/                 # attack, projectile, damage flow
    Movement/               # UnitMovement, DestinationMarker
    Camera/                 # RtsCameraController, CameraService
    Objectives/             # ObjectiveService, CaptureZone*
    Resources/              # ResourceService, TeamResourceState
    AI/                     # SimpleTeamAiController
    UI/                     # asmdef: RTSLab.UI (views + presenters)
    Feedbacks/              # asmdef: RTSLab.Integrations.Feel (FEEL adapter)
    Pooling/                # PoolService, IPoolable
    Debug/                  # asmdef: RTSLab.Debug
    Editor/                 # asmdef: RTSLab.Editor
  Tests/
    EditMode/               # asmdef: RTSLab.Tests.EditMode
  Docs/                     # this documentation set
```

> Note: `Scripts/` sub-folders group by feature, but the **asmdef** files sit at the boundaries listed in §3 (Core, DI, UI, Integrations.Feel, Debug, Editor, Tests). Feature folders under `Scripts/` (Teams, Input, Selection…) compile into `RTSLab.Runtime` unless otherwise marked.

---

## 5. Scene Architecture (Additive)

### 5.1 Scene list and ownership

| Scene | Loaded | Owns | Never contains |
|---|---|---|---|
| `00_Bootstrap` | First, stays | `ProjectLifetimeScope` (root DI), `Bootstrapper` boot flow | Gameplay objects, cameras, UI |
| `01_Global_UI` | Additive at boot, stays | Screen-space `Canvas`, HUD views, `UiLifetimeScope` | Gameplay logic |
| `02_Global_Lighting` | Additive at boot, stays | Directional light, URP global Volume/post, skybox | Scripts, cameras |
| `03_Global_Camera` | Additive at boot, stays | Single Main Camera rig, `RtsCameraController`, `CameraLifetimeScope` | Map geometry |
| `10_Map_Arena_01` | Additive on demand, **unloaded on transition** | Terrain plane, NavMesh, spawn points, capture zones, starting buildings/units, `MapLifetimeScope`, `MapContext` | Global systems, camera, HUD |
| `11_Map_Arena_02` / `12_Map_Arena_03` | Same as above | Same per-map ownership | Same |

**One camera, one HUD, one lighting rig — for the whole session.** Maps never bring their own. This is the single most important rule for avoiding additive-scene chaos.

### 5.2 Global vs per-map systems
- **Global (session-long):** DI root, SignalBus, teams/relations, scene loader, resources, pooling, factories, feedback, input, camera, HUD/presenters, objectives service.
- **Per-map (created & destroyed with the map):** `MapContext` (spawn points, bounds, objective list, team setup for this map), AI controllers for this map, the scene's authored units/buildings/zones.

### 5.3 Avoiding cross-scene reference chaos (the #1 footgun)
**Rule: no direct Inspector references across scene boundaries. Ever.** Objects find each other only through:
1. **DI services** (resolved, not `Find`-ed), and
2. **SignalBus signals** (fire-and-forget events).

A map's authored objects register themselves into the map's `IMapContext` (same scene, safe). Global systems query `IMapContext` through the interface. When the map unloads, its scope and context dispose cleanly — no dangling refs.

### 5.4 Spawn points
`SpawnPointAuthoring` (MonoBehaviour) sits in the map scene, tagged with a `TeamId` and a role (unit-spawn / building-anchor / objective). On map load, `MapContext` collects them (same-scene `GetComponentsInChildren`, once) and exposes `IMapContext.GetSpawnPoints(TeamId)`. Factories read the context — they never search the scene.

### 5.5 Map transitions
`SceneLoaderService` (implements `ISceneLoader`):
1. Fire `MapLoadStartedSignal`.
2. `EnqueueParent(projectScope)` so the incoming `MapLifetimeScope` parents to the root.
3. Additively load the new map; `await` until its `MapContext` reports ready (NavMesh present, spawns collected).
4. Fire `MapLoadedSignal(mapId)`; presenters/AI/objectives rebind via the signal.
5. Unload the previous map (its `MapLifetimeScope` disposes → per-map services released).

No `DontDestroyOnLoad` juggling for gameplay; only the Bootstrap root object is persistent.

### 5.6 Lighting / post-processing
Baseline directional light + one global URP Volume live in `02_Global_Lighting` and are shared. A map may add **local additive Volumes** inside its own scene for map-specific mood — but never a second camera or a second global light. At this scale we do **not** need a separate per-map lighting scene.

### 5.7 Scene ownership for Git
Because each scene is a **separate YAML file**, two people editing two different maps never conflict. Ownership: the lead owns the four Global scenes (they change rarely); each map scene has exactly one owner at a time. See `03_Workflows.md §Git`.

---

## 6. Dependency Injection Design (VContainer)

Goal: **DI is invisible to non-programmers.** They place prefabs and fill Inspector fields. Wiring happens in LifetimeScopes they never open.

### 6.1 LifetimeScope hierarchy

```
ProjectLifetimeScope            (00_Bootstrap, DontDestroyOnLoad) — session-long pure services
 ├─ CameraLifetimeScope         (03_Global_Camera)  — camera controller + ICameraService
 ├─ UiLifetimeScope             (01_Global_UI)      — views + presenters
 └─ MapLifetimeScope            (10_/11_/12_ map)   — per-map services, AI, MapContext   [created/disposed per map]
```

Child scopes parent to the root via VContainer's additive pattern:
```csharp
using (LifetimeScope.EnqueueParent(projectScope))
{
    await sceneLoader.LoadAdditive(sceneName);   // the scene's LifetimeScope auto-parents here
}
```

### 6.2 Registration boundaries

| Scope | Registers |
|---|---|
| **ProjectLifetimeScope** | `SignalBus`, `ILogService`, `ITeamService`, `ITeamRelationService`, `ISceneLoader`, `IResourceService`, `IPoolService`, `IUnitFactory`, `IBuildingFactory`, `IFeedbackService`, `FeedbackRouter`, `IObjectiveService` |
| **CameraLifetimeScope** | `ICameraService` (registers the in-scene `RtsCameraController` via `RegisterComponentInHierarchy`) |
| **UiLifetimeScope** | UI presenters (`IStartable`/`IInitializable`) + registers in-scene views via `RegisterComponentInHierarchy` |
| **MapLifetimeScope** | `IMapContext` (the scene's `MapContext`), `IInputService`? no — input is global; AI controllers (`SimpleTeamAiController` as `ITickable`), capture-zone bindings |

> `IInputService` is global → ProjectLifetimeScope. `ISelectionService` and `ICommandService` are global (they operate on the current map through `IMapContext`) → ProjectLifetimeScope.

### 6.3 How injected services reach scene objects safely
Three sanctioned patterns — nothing else:
1. **Pure services** (no scene presence): plain classes registered in a scope; injected by constructor with `[Preserve]`.
2. **Scene MonoBehaviours that need services** (camera controller, presenters, AI): registered via `builder.RegisterComponentInHierarchy<T>()` in the owning scope; receive services through **method injection** `[Inject] public void Construct(...)`.
3. **Runtime-spawned objects** (units/buildings from factories): the factory uses `IObjectResolver.Instantiate(prefab)` so the new instance and its components get injected on creation.

### 6.4 Factories & pools
- `IUnitFactory` / `IBuildingFactory` create configured, injected, team-colored instances from a `UnitDefinition`/`BuildingDefinition` at a position. They pull from `IPoolService`, apply the team color via `TeamColorApplier`, and fire `UnitSpawnedSignal`.
- `IPoolService` wraps `UnityEngine.Pool.ObjectPool<T>` keyed by prefab. Used for VFX, move markers, damage numbers, projectiles, and (optionally) units.

### 6.5 What must NEVER be injected
- Unity static APIs (`Time`, `Input`, `SceneManager`) into domain code — wrap them (`IInputService`, `ISceneLoader`).
- `MMF_Player` / any FEEL type outside `Integrations.Feel`.
- Concrete MonoBehaviours as dependencies of pure services (depend on the **interface**, e.g. `IHealth`, not `HealthComponent`).
- Per-frame transient data or scene view objects held as long-lived fields in root services.
- Data authoring components that carry only data (e.g. `UnitAuthoring`) — they are **read**, not injected.

### 6.6 Interface roster — necessary vs optional for the 4-week scope

| Interface | 4-week? | Notes |
|---|---|---|
| `SignalBus` (event bus) | **Necessary** | Replaces `IUIEventBus`/`IGameEventBus` with typed signals |
| `ILogService` | **Necessary** | Injected logging; teaches "don't call Debug.Log in domain" |
| `ITeamService` | **Necessary** | Resolve `TeamDefinition` by `TeamId`; list active teams |
| `ITeamRelationService` | **Necessary** | `(a,b) -> TeamRelation` from a data matrix |
| `ISceneLoader` | **Necessary** | Additive load/unload + map transitions |
| `IInputService` | **Necessary** | Wraps Input System into high-level intents |
| `ISelectionService` | **Necessary** | Current selection set + rules + `SelectionChangedSignal` |
| `ICommandService` | **Necessary** | Turns a context click into per-unit commands |
| `ICameraService` | **Necessary** | Camera control + `ScreenPointToGroundRay` |
| `IFeedbackService` | **Necessary** | FEEL seam (Null impl until FEEL lands) |
| `IPoolService` | **Necessary** | Pooling for transient objects |
| `IUnitFactory` | **Necessary** | Spawn units with DI + team color |
| `IMapContext` | **Necessary** | Per-map spawn points, bounds, objectives |
| `IResourceService` | **Necessary (placeholder)** | Per-team resource counters + `ResourcesChangedSignal` |
| `IObjectiveService` | **Necessary** | Track objectives, win/lose |
| `IBuildingFactory` | Week 3 | Buildings arrive Week 3 |
| `IAiService` / AI controller | Week 2–3 | Simple scripted controller, not a service graph |
| `ICombatService` | **Optional** | Fold damage into `IHealth.ApplyDamage` + signals instead |
| `IMovementService` / `IPathService` | **Optional** | NavMeshAgent per-unit component suffices |
| `ISaveService` | Seam only | Interface exists; no implementation |
| `IFogOfWarService` | Seam only | Interface exists; no implementation |

---

## 7. Data-Driven Design Rules

Clear separation so authors know *where* a value lives.

| Lives in… | Contains | Examples | Never contains |
|---|---|---|---|
| **ScriptableObject (definition)** | *Shared, immutable design data* | `UnitDefinition.maxHealth`, `TeamDefinition.color`, `MapDefinition.objectives` | Runtime state, scene refs, per-instance values |
| **Scene authoring component** | *This placed instance's setup* | which `TeamId` this spawn point is, this zone's radius, this building's spawn transform | Design data duplicated from SO, cross-scene refs |
| **Runtime state (plain C# / component)** | *Live, changing values* | current health, current owner of a zone, selection set, resource counts | Nothing persisted to SO at runtime |

**Golden rule:** *Never mutate a ScriptableObject at runtime.* SOs are read-only design data; runtime values live in components/services. (Common beginner bug — call it out in review.)

ScriptableObjects used: `TeamDefinition`, `TeamSetupDefinition`, `UnitDefinition`, `BuildingDefinition`, `AbilityDefinition` (placeholder), `ObjectiveDefinition`, `MapDefinition`, `FeedbackDefinition` (+ `FeedbackLibrary`).

---

## 8. FEEL Abstraction Layer (the decoupling seam)

**Core/Runtime/UI never reference FEEL.** Two sanctioned ways to trigger feedback, both crossing into `Integrations.Feel` only through Core types:

1. **Signal-driven (preferred for reactive feedback).** Gameplay fires typed signals (`UnitDamagedSignal`, `ZoneCapturedSignal`, `UnitDiedSignal`…). A `FeedbackRouter` living in `Integrations.Feel` subscribes to those signals and plays the mapped feedback. Gameplay code doesn't even know feedback exists — it just reports facts.
2. **Explicit one-shot** via `IFeedbackService.Play(FeedbackId id, in FeedbackContext ctx)` for feedback that isn't a natural signal (e.g. the move-command ground marker).

Mapping is data: `FeedbackDefinition` (SO) maps a semantic `FeedbackId` (enum: `SelectionConfirmed`, `MoveMarker`, `CaptureComplete`, `UnitDamaged`, `UnitDeath`, `BuildingPlaced`, `AbilityActivated`) to an `MMF_Player` prefab, pooled via `IPoolService`. `FeedbackLibrary` (SO) holds the set.

Implementations of `IFeedbackService`:
- `NullFeedbackService` (in Runtime) — no-op, ships day one, used until FEEL is imported and in tests.
- `FeelFeedbackService` (in Integrations.Feel) — the only class that touches `MoreMountains.Feedbacks`.

Swap FEEL later → replace `Integrations.Feel`; Core/Runtime/UI don't recompile against it.

---

## 9. Implementation notes (living — updated as packages land)

- **`SignalBus` and the `ILogService` interface live in `Core`**, not Runtime. They are dependency-free primitives every layer needs; keeping them in Core lets `UI` and `Integrations.Feel` depend on them without referencing `Runtime`. Their impls (`UnityLogService`, `SceneLoaderService`) stay in Runtime.
- **Week-1 DI uses a single root scope.** `ProjectLifetimeScope` (in `00_Bootstrap`) registers every service, and the global camera rig + `BoxSelectionView` live in `00_Bootstrap` so `RegisterComponentInHierarchy` can find them. The child-scope split (`GlobalLifetimeScope` for presentation, `MapLifetimeScope` per map) is introduced when maps gain their own services — at which point the camera-dependent services (`ISelectionService`, `ICommandService`, `PlayerInputController`) move into the scope that owns the camera. The map scene already loads **additively** today (via `Bootstrapper` → `ISceneLoader`), so additive loading is demonstrated from day one.
- **Each feature owns its DI registration** via a static helper (`TeamsRegistration`, `UnitsRegistration`, `InteractionRegistration`) that `ProjectLifetimeScope` calls.
- **Testable-slice spawning**: `DebugSpawnService` (dev-only entry point) spawns a row of player units through `IUnitFactory` on `MapLoadedSignal`, so selection/movement work before UI/AI/map authoring exist. Clear its unit reference to disable.
- **Package status**: Package 0 ✅ · Week 1 ✅ · Week 2 (combat, capture, economy, objectives, AI) ✅ — all code-complete & compiling. Remaining: Week 3–4 (buildings, FEEL, UI, extra maps) + the Unity authoring per `Team_Tasks.md` (tasks split by role). **The authoritative built inventory is `01_Script_Manifest → BUILT STATUS`.**
- **Built-vs-planned deltas** (this doc's §5–6 describe the *planned* full model; here's what's actually built): the AI is a single `AiDirector` (`ITickable`) in the **root** scope, not `SimpleTeamAiController` per map. `MapLifetimeScope` currently only **injects scene-placed objects** (zones + hand-placed units) — the planned per-map `IMapContext`/`MapContext` and per-map *service* scopes are **not built**; all services live in the one root scope. `IResourceService` uses a `Dictionary` (there is no `TeamResourceState`). Registries `ISelectableRegistry`/`ICaptureZoneRegistry`/`IUnitRegistry` were added beyond the plan.
