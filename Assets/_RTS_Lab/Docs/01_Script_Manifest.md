# RTS Production Lab — Script Manifest (01)

Legend — **Type**: `IFace` interface · `Svc` service (plain C#) · `MB` MonoBehaviour · `SO` ScriptableObject · `View` UI view · `Presenter` UI presenter · `Scope` LifetimeScope/installer · `Factory` · `Authoring` inspector-authoring MB · `Data` data model/struct/enum.
**Scope**: `G` global (session) · `M` per-map · `A` asset · `—` n/a.
**Non-prog**: does a non-programmer touch it in the Inspector? ✅ author-facing · ⬜ code-only.

---

## ✅ BUILT STATUS (authoritative — reflects the actual code; the plan tables below may differ)

**Status:** Package 0 (DI · `SignalBus` · scene loader) ✅ · Week 1 (teams · camera · input · selection · units · movement · commands · pooling · factory) ✅ · Week 2 (combat · capture · economy · objectives · AI) ✅ — **all code-complete & compiling**. Week 3–4 (buildings · FEEL · UI · extra maps) not started.

Where this section disagrees with the plan tables below, **this section wins**. Key deltas from the original plan:
- **`SignalBus` and the `ILogService` interface live in `RTSLab.Core`** (not Runtime) — dependency-free primitives every layer needs.
- **Event bus = `SignalBus` + typed signal structs** — the planned `IGameEventBus`/`IUIEventBus` were not built.
- **AI = `AiDirector`** — one `ITickable` director for all non-player teams, registered in `ProjectLifetimeScope` (not `SimpleTeamAiController` in a map scope).
- **Commands use a `CommandRequest` value** dispatched to `ICommandReceiver` — no `ICommand` object hierarchy.
- **`MapLifetimeScope` only injects scene-placed objects** (zones + hand-placed units). Services live in one root scope; the planned per-map `IMapContext`/`MapContext` and per-map service scopes were **not** built (single-root-scope model — see `00 §9`).
- **`ResourceService` uses a `Dictionary<int,int>`** — there is no `TeamResourceState` class.
- **Registries added** (not in the original plan): `ISelectableRegistry`, `ICaptureZoneRegistry`, `IUnitRegistry`.
- **Dev helper added**: `DebugSpawnService` + `DebugSpawnSettings`.

### Actual scripts on disk (by assembly)

**`RTSLab.Core`** — `TeamId`, `TeamRelation`, `ITeamService`, `ITeamRelationService`; SOs `TeamDefinition`, `TeamSetupDefinition` (+`RelationOverride`), `UnitDefinition`, `ObjectiveDefinition` (+`ObjectiveType`), `BootConfig`; component interfaces `ITeamMember`, `ITeamAssignable`, `IHealth`, `ISelectable`, `IMovable`, `ICommandReceiver`, `IAttacker`, `ICaptureZone`; service interfaces `ISceneLoader`, `IInputService`, `ISelectionService`, `ICommandService`, `ICameraService`, `IPoolService`, `IUnitFactory`, `IResourceService`, `IObjectiveService`, `ICaptureZoneRegistry`, `IUnitRegistry`; `CommandType`+`CommandRequest`; `ObjectiveProgress`; `ILogService`; `SignalBus` + signal files (`Scene`, `Gameplay`, `Capture`, `Economy`, `Objective`).

**`RTSLab.Runtime`** — infra `UnityLogService`, `SceneLoaderService`, `PoolService`; teams `TeamService`, `TeamRelationService`, `TeamRelationRules`, `TeamComponent`, `TeamColorApplier`, `TeamsRegistration`; input/camera `InputService`, `RtsCameraController`; selection `SelectionService`, `ISelectableRegistry`, `SelectableComponent`, `SelectionRingView`, `BoxSelectionView`, `PlayerInputController`, `InteractionRegistration`; units `UnitAuthoring`, `UnitController`, `HealthComponent`, `UnitMovement`, `UnitCommandReceiver`, `UnitFactory`, `UnitsRegistration`; combat `UnitAttack`; movement `DestinationMarker`; capture `CaptureZoneAuthoring`, `CaptureZoneController`, `CaptureZoneRegistry`; economy `ResourceService`, `CaptureResourcesRegistration`; objectives/AI `UnitRegistry`, `ObjectivesConfig`, `ObjectiveService`, `AiDirector`, `ObjectivesAiRegistration`; debug `DebugSpawnSettings`, `DebugSpawnService`.

**`RTSLab.DI`** — `ProjectLifetimeScope` (root — registers everything via the per-feature `*Registration` helpers), `MapLifetimeScope` (injects scene objects), `Bootstrapper`.

**`RTSLab.Tests.EditMode`** — `TeamRelationRulesTests`.

> Each feature exposes a static `*Registration` class (its DI wiring); `ProjectLifetimeScope` calls them. That replaced the planned separate "Installer" scripts.

---

## RTSLab.Core — domain (`Scripts/Core/…`)

### Teams & relations (`Core/Teams`)
| Script | Type | Responsibility | Inspector | DI deps | Emits/Listens | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `TeamId` | Data | `readonly struct` wrapping an int index (0..N-1) + static `Player/EnemyA/EnemyB/Neutral`; equatable | — | — | — | ⬜ | — |
| `TeamRelation` | Data | enum `Self, Ally, Enemy, Neutral` | — | — | — | ⬜ | — |
| `ITeamService` | IFace | resolve `TeamDefinition` by `TeamId`; enumerate active teams | — | — | — | ⬜ | G |
| `ITeamRelationService` | IFace | `Relation(TeamId a, TeamId b) -> TeamRelation` | — | — | — | ⬜ | G |

### Definitions (`Core/Definitions`) — all ScriptableObjects, author-facing
| Script | Type | Responsibility | Inspector fields | Non-prog | Scope |
|---|---|---|---|---|---|
| `TeamDefinition` | SO | one team's design data | `teamId`, `displayName`, `color`, `isPlayerControlled`, `startingResources`, `icon?` | ✅ | A |
| `TeamSetupDefinition` | SO | the 4-team roster + relation matrix for a scenario | `teams[]`, `relationMatrix` | ✅ | A |
| `UnitDefinition` | SO | unit design data | `displayName`, `prefab`, `maxHealth`, `moveSpeed`, `hasAttack`, `attackRange`, `attackDamage`, `attackCooldown`, `cost` | ✅ | A |
| `BuildingDefinition` | SO | building design data | `displayName`, `prefab`, `maxHealth`, `producesUnit?`, `productionInterval`, `spawnOffset`, `footprint`, `cost` | ✅ | A |
| `AbilityDefinition` | SO | **placeholder** ability data (no execution) | `displayName`, `cooldown`, `feedbackId` | ✅ | A |
| `ObjectiveDefinition` | SO | one objective | `type` (CaptureZones/SpawnUnits/DestroyEnemies/Survive), `targetCount`, `targetSeconds`, `owningTeam`, `description` | ✅ | A |
| `MapDefinition` | SO | map metadata | `sceneName`, `displayName`, `teamSetup`, `objectives[]`, `cameraBounds` | ✅ | A |
| `FeedbackId` | Data | enum of semantic feedbacks | — | ⬜ | — |
| `FeedbackDefinition` | SO | maps one `FeedbackId` → MMF prefab | `id`, `feedbackPrefab`, `poolPrewarm` | ✅ | A |
| `FeedbackLibrary` | SO | set of `FeedbackDefinition` | `entries[]` | ✅ | A |

### Component interfaces (`Core/Interfaces`) — segregated, small
| Script | Type | Responsibility | Scope |
|---|---|---|---|
| `IHealth` | IFace | `Current/Max`, `ApplyDamage(amount, source)`, `IsDead` | M |
| `ITeamMember` | IFace | `TeamId Team { get; }` | M |
| `ISelectable` | IFace | `Select()/Deselect()`, `Team`, `Transform` | M |
| `ICommandReceiver` | IFace | `Issue(ICommand, bool queue)` | M |
| `IAttacker` | IFace | `TryAttack(IHealth target)`, `Range`, `CanAttack` | M |
| `IMovable` | IFace | `MoveTo(Vector3)`, `Stop()`, `IsMoving` | M |
| `IMapContext` | IFace | spawn points, bounds, objectives, `IsReady` | M |
| `ISaveService` | IFace | **seam only** — `Save()/Load()` no impl | G |
| `IFogOfWarService` | IFace | **seam only** — future module | G |

### Service interfaces (`Core/Interfaces`)
| Script | Type | Responsibility | Scope |
|---|---|---|---|
| `ISceneLoader` | IFace | additive load/unload, map transition | G |
| `IInputService` | IFace | high-level input intents (events) | G |
| `ISelectionService` | IFace | selection set, rules, current selection query | G |
| `ICommandService` | IFace | context click → per-unit commands | G |
| `ICameraService` | IFace | pan/zoom control, `ScreenPointToGroundRay`, set bounds | G |
| `IFeedbackService` | IFace | `Play(FeedbackId, in FeedbackContext)` | G |
| `IPoolService` | IFace | `Get/Release` pooled instances | G |
| `IUnitFactory` | IFace | `Create(UnitDefinition, TeamId, Vector3)` | G |
| `IBuildingFactory` | IFace | `Create(BuildingDefinition, TeamId, Vector3)` | G |
| `IResourceService` | IFace | per-team resource get/add/spend | G |
| `IObjectiveService` | IFace | track/evaluate objectives, win/lose | G |

### Commands (`Core/Commands`)
| Script | Type | Responsibility | Non-prog | Scope |
|---|---|---|---|---|
| `ICommand` | IFace | `Execute(UnitController)` | ⬜ | M |
| `CommandType` | Data | enum `Move, Attack, Stop, Capture, Hold` | ⬜ | — |
| `CommandRequest` | Data | struct: screen/world point, resolved target, `queue` flag | ⬜ | — |

### Signals (`Core/Signals`) — typed structs fired on `SignalBus`
| Signal | Payload | Fired by | Listened by |
|---|---|---|---|
| `SelectionChangedSignal` | current `IReadOnlyList<ISelectable>` | SelectionService | SelectionPanelPresenter, FeedbackRouter |
| `CommandIssuedSignal` | `CommandType`, point/target | CommandService | CommandDebugger, FeedbackRouter |
| `UnitSpawnedSignal` | `UnitController`, `TeamId` | UnitFactory | ObjectiveService, AI, debuggers |
| `UnitDamagedSignal` | target, amount, source | HealthComponent | FeedbackRouter, health bars |
| `UnitDiedSignal` | `UnitController`, `TeamId` | HealthComponent | ObjectiveService, AI, FeedbackRouter |
| `ZoneCaptureProgressSignal` | zone, 0..1, capturing team | CaptureZoneController | CaptureProgressView, FeedbackRouter |
| `ZoneCapturedSignal` | zone, newTeam, oldTeam | CaptureZoneController | ObjectiveService, ResourceService, FeedbackRouter |
| `ResourcesChangedSignal` | `TeamId`, newValue | ResourceService | ResourcePresenter |
| `ObjectiveUpdatedSignal` | objective, progress | ObjectiveService | ObjectivePresenter |
| `GameEndedSignal` | result (Win/Lose) | ObjectiveService | HudPresenter, FeedbackRouter |
| `MapLoadStartedSignal` / `MapLoadedSignal` | mapId | SceneLoaderService | presenters, AI, camera |

### Runtime model (`Core/Model`)
| Script | Type | Responsibility | Scope |
|---|---|---|---|
| `TeamResourceState` | Data | mutable per-team resource counter | G |
| `FeedbackContext` | Data | struct: position, rotation, optional team/target for a feedback | — |
| `SelectionRules` | Data | pure rule: "is this selectable by the controlling team?" | G |

---

## RTSLab.Runtime — services & systems (`Scripts/…`, asmdef `RTSLab.Runtime`)

### Infrastructure services
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `SignalBus` | Svc | typed pub/sub (in-project, studio-API shape) — **lives in `RTSLab.Core`**, not Runtime | — | — | ⬜ | G |
| `LogService` | Svc | `ILogService` → Unity console (runtime logging seam) | — | — | ⬜ | G |
| `TeamService` | Svc | `ITeamService` over a `TeamSetupDefinition` | — | setup SO | ⬜ | G |
| `TeamRelationService` | Svc | `ITeamRelationService` over the relation matrix | — | setup SO | ⬜ | G |
| `SceneLoaderService` | Svc | `ISceneLoader`; additive load/unload, `EnqueueParent`, transition flow | — | SignalBus, LogService | emits Map*Signal | ⬜ | G |
| `ResourceService` | Svc | `IResourceService`; per-team `TeamResourceState` | — | ITeamService, SignalBus | emits ResourcesChanged | ⬜ | G |
| `PoolService` | Svc | `IPoolService` over `UnityEngine.Pool` | — | — | ⬜ | G |
| `UnitFactory` | Factory | `IUnitFactory`; instantiate+inject+color+register unit | — | IObjectResolver, IPoolService, ITeamService, SignalBus | emits UnitSpawned | ⬜ | G |
| `BuildingFactory` | Factory | `IBuildingFactory` (Week 3) | — | same as above | — | ⬜ | G |

### Teams (`Scripts/Teams`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `TeamColorApplier` | MB | apply `TeamDefinition.color` to this object's renderers (shared material via MPB) | `renderers[]` | ITeamService (method-inject) | ✅ | M |
| `TeamComponent` | MB | `ITeamMember`; holds this instance's `TeamId` | `teamId` | — | ✅ | M |

### Input (`Scripts/Input`)
| Script | Type | Responsibility | Inspector | DI deps | Emits | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `InputService` | Svc | `IInputService`; reads `InputSystem_Actions`, exposes intents (select, box, context, camera pan/zoom, control groups, escape) | — | — | C# events | ⬜ | G |
| `PlayerInputController` | Svc(`ITickable`) | subscribes to `IInputService`, calls Selection/Command/Camera services | — | IInputService, ISelectionService, ICommandService, ICameraService | — | ⬜ | G |

### Selection (`Scripts/Selection`)
| Script | Type | Responsibility | Inspector | DI deps | Emits | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `SelectionService` | Svc | `ISelectionService`; hold set, single/box add, team rules | — | ITeamService, ICameraService, SignalBus | SelectionChanged | ⬜ | G |
| `SelectableComponent` | MB | `ISelectable`; toggles ring, exposes team | `ring` (child) | — | — | ✅ | M |
| `SelectionRingView` | MB | placeholder ring visual under a unit | `color`, `renderer` | — | — | ✅ | M |
| `BoxSelectionView` | View | draws the drag rectangle (screen-space) | `rectImage` | — | — | ⬜ | G |

### Commands (`Scripts/Commands`)
| Script | Type | Responsibility | DI deps | Emits | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `CommandService` | Svc | `ICommandService`; raycast context click, classify (ground/enemy/zone) via relations, dispatch commands to selection | ICameraService, ITeamRelationService, SelectionService, SignalBus, IFeedbackService | CommandIssued | ⬜ | G |
| `MoveCommand` | Svc(cmd) | `ICommand`; move receiver to point | — | — | ⬜ | M |
| `AttackCommand` | Svc(cmd) | `ICommand`; set attack target | — | — | ⬜ | M |
| `StopCommand` | Svc(cmd) | `ICommand`; halt movement/attack | — | — | ⬜ | M |
| `CaptureCommand` | Svc(cmd) | `ICommand`; move into a zone | — | — | ⬜ | M |

### Units (`Scripts/Units`)
| Script | Type | Responsibility | Inspector | DI deps | Emits/Listens | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `UnitAuthoring` | Authoring | scene/prefab authoring: which `UnitDefinition`, initial `TeamId` | `definition`, `teamId` | — | — | ✅ | M |
| `UnitController` | MB | thin composition root of one unit (holds refs to its components); **not** a god object | (auto-wired) | method-inject: ILog | listens: death | ⬜ | M |
| `HealthComponent` | MB | `IHealth`; hp, `ApplyDamage`, death | `maxHealth` (or from def) | SignalBus (method-inject) | UnitDamaged, UnitDied | ✅ | M |
| `UnitMovement` | MB | `IMovable`; wraps `NavMeshAgent` | `agent`, `stoppingDistance` | — | — | ✅ | M |
| `UnitCommandReceiver` | MB | `ICommandReceiver`; runs/queues commands on this unit | `maxQueue` | — | — | ⬜ | M |
| `UnitAttack` | MB | `IAttacker`; range/cooldown/damage, target validation | (from def) | ITeamRelationService (method-inject) | — | ✅ | M |

### Movement (`Scripts/Movement`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `DestinationMarker` | MB | pooled ground marker on move command | `lifetime` | — | ✅ | G |

### Buildings (`Scripts/Buildings`) — Week 3
| Script | Type | Responsibility | Inspector | DI deps | Emits | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `BuildingAuthoring` | Authoring | which `BuildingDefinition`, `TeamId`, spawn transform | `definition`, `teamId`, `spawnPoint` | — | — | ✅ | M |
| `BuildingController` | MB | composition root of a building | (auto-wired) | method-inject | — | ⬜ | M |
| `UnitProducer` | MB | spawn `producesUnit` every `productionInterval` at spawn point | (from def) | IUnitFactory (method-inject) | UnitSpawned | ✅ | M |
| `BuildingPlacementController` | MB | **optional** ghost placement + grid snap | `ghostPrefab`, `gridSize` | ICameraService, IBuildingFactory | — | ⬜ | M |

### Combat (`Scripts/Combat`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `Projectile` | MB | **optional**, pooled travel + hit → `ApplyDamage` | `speed` | IPoolService | ⬜ | G |

> Combat needs no `ICombatService`: `UnitAttack` validates target via `ITeamRelationService`, applies `IHealth.ApplyDamage`, and death/damage flow through signals.

### Camera (`Scripts/Camera`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `RtsCameraController` | MB | `ICameraService`; WASD pan, edge pan (opt), scroll zoom, middle-drag (opt), bounds, smoothing, ground ray | `panSpeed`, `zoomMin/Max`, `edgePan`, `smoothing` | IInputService (method-inject) | ✅ | G |

### Objectives & capture (`Scripts/Objectives`)
| Script | Type | Responsibility | Inspector | DI deps | Emits/Listens | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `ObjectiveService` | Svc | `IObjectiveService`; load `ObjectiveDefinition[]` from map, listen to signals, evaluate win/lose | — | SignalBus, ITeamService | listens Zone/Unit signals; emits ObjectiveUpdated, GameEnded | ⬜ | G |
| `CaptureZoneAuthoring` | Authoring | zone setup: owning `TeamId`, radius, capture time | `owningTeam`, `radius`, `captureSeconds` | — | — | ✅ | M |
| `CaptureZoneController` | MB | detect units in trigger, compute progress, flip ownership, color | (from authoring) | ITeamRelationService, SignalBus (method-inject) | ZoneCaptureProgress, ZoneCaptured | ⬜ | M |

### Resources (`Scripts/Resources`)
| Script | Type | Responsibility | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|
| `ResourceService` | Svc | (see infrastructure) — per-team counters | ITeamService, SignalBus | ⬜ | G |

### AI (`Scripts/AI`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `SimpleTeamAiController` | Svc(`ITickable`) | for one AI team: on interval, produce units, send idle units to nearest enemy zone, attack nearby enemies — **via `ICommandService`/receivers** | — | ICommandService, ITeamRelationService, IMapContext, SignalBus | ⬜ | M |
| `AiProfileDefinition` | SO | **optional** AI tuning (interval, aggression) | `spawnInterval`, `aggression` | ✅ | A |

### Map (`Scripts/SceneManagement` + `Prefabs/Map`)
| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `MapContext` | MB | `IMapContext`; collect spawn points, bounds, objectives; report ready | `bounds`, `mapDefinition` | — | ✅ | M |
| `SpawnPointAuthoring` | Authoring | mark a spawn: `TeamId`, role | `teamId`, `role` | — | ✅ | M |

---

## RTSLab.UI — views + presenters (`Scripts/UI`, asmdef `RTSLab.UI`)
Views are dumb (fields + setters). Presenters hold the logic and subscribe to signals. **No view finds gameplay objects; no presenter contains gameplay rules.**

| Script | Type | Responsibility | Inspector | DI deps | Listens | Non-prog | Scope |
|---|---|---|---|---|---|---|---|
| `HudRootView` | View | root HUD layout refs | child view refs | — | — | ✅ | G |
| `SelectionPanelView` | View | show selected unit/count/health | text/icon refs | — | — | ✅ | G |
| `SelectionPanelPresenter` | Presenter | fill panel from selection | — | SignalBus, ITeamService | SelectionChanged | ⬜ | G |
| `ResourceView` | View | show a team's resource number | text ref | — | — | ✅ | G |
| `ResourcePresenter` | Presenter | push resource updates | — | SignalBus, IResourceService | ResourcesChanged | ⬜ | G |
| `ObjectiveTrackerView` | View | list objectives + progress | row template | — | — | ✅ | G |
| `ObjectivePresenter` | Presenter | fill objectives, win/lose banner | — | SignalBus, IObjectiveService | ObjectiveUpdated, GameEnded | ⬜ | G |
| `WorldHealthBarView` | View | world-space bar over a unit | fill image | — | — | ✅ | M |
| `CaptureProgressView` | View | world-space capture ring/bar over a zone | fill image | — | — | ✅ | M |
| `WorldToScreenBinder` | MB | position a world-space UI element each frame (batched) | `target`, `offset` | ICameraService | ⬜ | M |
| `HudPresenter` | Presenter | top-level HUD state, debug team switch hooks | — | SignalBus | Map*, GameEnded | ⬜ | G |

---

## RTSLab.Integrations.Feel — FEEL adapter (`Scripts/Feedbacks`, asmdef `RTSLab.Integrations.Feel`)
**Only assembly that references MoreMountains.**

| Script | Type | Responsibility | Inspector | DI deps | Non-prog | Scope |
|---|---|---|---|---|---|---|
| `FeelFeedbackService` | Svc | `IFeedbackService` via pooled `MMF_Player` from `FeedbackLibrary` | — | IPoolService, FeedbackLibrary | ⬜ | G |
| `FeedbackRouter` | Svc(`IInitializable`) | subscribe gameplay signals → play mapped feedback | — | SignalBus, IFeedbackService | ⬜ | G |
| `NullFeedbackService` | Svc | no-op `IFeedbackService` (ships day one, tests) — *lives in Runtime* | — | — | ⬜ | G |

---

## RTSLab.DI — composition root (`Scripts/DI`, asmdef `RTSLab.DI`)
| Script | Type | Responsibility | Non-prog | Scope |
|---|---|---|---|---|
| `ProjectLifetimeScope` | Scope | register session services, factories, pools, feedback, objectives | ⬜ | G |
| `CameraLifetimeScope` | Scope | register in-scene camera controller as `ICameraService` | ⬜ | G |
| `UiLifetimeScope` | Scope | register UI views + presenters | ⬜ | G |
| `MapLifetimeScope` | Scope | register `MapContext`, AI controllers, capture bindings | ⬜ | M |
| `Bootstrapper` | MB/`IStartable` | boot flow: load global scenes → load first map → signal ready | ⬜ | G |
| `CoreServicesInstaller` (opt) | Scope | split registration for readability | ⬜ | G |

---

## RTSLab.Debug — dev tools (`Scripts/Debug`, asmdef `RTSLab.Debug`)
| Script | Type | Responsibility | Non-prog | Scope |
|---|---|---|---|---|
| `TeamDebugger` | MB | overlay: teams, relations, controllable flags | ⬜ | G |
| `SelectionDebugger` | MB | overlay: current selection contents | ⬜ | G |
| `CommandDebugger` | MB | log/overlay last commands | ⬜ | G |
| `SceneControlPanel` | MB | buttons: load/unload each map | ✅ (dev) | G |
| `SpawnDebugPanel` | MB | buttons: spawn unit for chosen team | ✅ (dev) | G |
| `CaptureZoneDebugView` | MB | gizmo/overlay of zone state | ⬜ | M |
| `FpsOverlay` | MB | fps + frame time text | ⬜ | G |
| `MapGizmos` | MB | gizmos: bounds, spawn points, ranges, zones | ⬜ | M |

## RTSLab.Editor — editor tooling (`Scripts/Editor`, asmdef `RTSLab.Editor`, Editor-only)
| Script | Type | Responsibility | Non-prog | Scope |
|---|---|---|---|---|
| `CreateFolderStructureTool` | Editor | menu: scaffold `_RTS_Lab` folders | ✅ | — |
| `TeamDefinitionEditor` (opt) | Editor | nicer inspector for team color/relation | ✅ | — |
| `MapDefinitionEditor` (opt) | Editor | validate map scene + objectives | ✅ | — |

## RTSLab.Tests.EditMode — domain tests (`Tests/EditMode`)
| Script | Type | Responsibility | Scope |
|---|---|---|---|
| `TeamRelationServiceTests` | Test | relation matrix correctness (self/ally/enemy/neutral) | — |
| `ResourceServiceTests` | Test | add/spend/clamp + signal fired | — |
| `ObjectiveServiceTests` | Test | progress + win/lose evaluation from fake signals | — |
| `SelectionRulesTests` | Test | only controllable-team units selectable | — |

---

### Script count summary
~**90 scripts** total; ~**55 necessary** for the 4-week slice, the rest optional/seams (buildings placement, projectiles, abilities, save/fog seams, editor niceties). Roughly **20 are author-facing** (✅) — the surface a non-programmer actually touches.
