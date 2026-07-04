# RTS Production Lab — Workflows (03)

Git workflow, prefab rules, non-programmer authoring recipes, performance checklist, debug tools. Written so a Unity-new modeler and a tech artist can follow without touching code.

---

## 1. Git Workflow (3 people)

### 1.1 Roles for ownership
- **You (lead):** all `Scripts/`, all asmdefs, the 4 **Global** scenes, base prefabs, DI, `MapDefinition`/`TeamSetupDefinition`.
- **Modeler:** placeholder prefab variants, unit/building prefab visuals, materials, new map scenes assigned to them.
- **Tech artist:** FEEL feedback prefabs (`Prefabs/VFX`), `FeedbackDefinition` assets, VFX sockets, world-space UI prefab visuals, map scenes assigned to them.

### 1.2 Branching & commits
- `main` is protected; nobody commits directly.
- Branch names: `feat/<area>-<short>`, `fix/<area>-<short>`, `content/<map-or-prefab>`, `docs/<topic>`.
- Small PRs. Commit messages: `area: imperative summary` (e.g. `selection: add box-select rect test`).
- One PR = one scene or one prefab family when touching binary-ish YAML (see conflicts).

### 1.3 Avoiding YAML/scene/prefab conflicts (the core discipline)
- **Force Text serialization + Visible Meta Files** (Editor → Project Settings; already the default for this repo — verify).
- **Enable Smart Merge (UnityYAMLMerge)** in `.git/config` / `.gitattributes` for `*.unity` and `*.prefab`. Add a `.gitattributes` entry using `merge=unityyamlmerge`.
- **One editor per scene at a time.** Scenes don't merge well even with Smart Merge — coordinate ownership, don't parallel-edit the same scene.
- **Prefer prefabs over scene edits.** Put gameplay objects in prefabs; keep scenes thin (just placed instances + context). A prefab edit rarely conflicts with a scene edit.
- **Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`** — already handled by `.gitignore`. Commit `.meta` files always (they carry GUIDs; missing meta = broken references for teammates).
- Pull → resolve → test in Editor **before** pushing. Enter Play mode on the affected scene as part of review.

### 1.4 PR review "in Unity"
Reviewer checks out the branch, opens the scene/prefab, and verifies:
- No accidental prefab overrides left un-applied or wrongly applied (see §2).
- No broken (missing-script / missing-GUID) references.
- Play mode boots from `00_Bootstrap` without console errors.

### 1.5 Required docs per change
- New system → add/adjust a note in the relevant `Docs/` file.
- New author-facing prefab/SO → add a line to the matching recipe in §3.

---

## 2. Prefab Rules

### 2.1 Base prefabs
- One **base** per family: `Unit_Base`, `Building_Base`, `CaptureZone_Base`, world-UI prefabs.
- Base holds the full component composition (from `01_Script_Manifest`), colliders, and a `TeamColorApplier`. Base uses a **neutral/grey** placeholder material.

### 2.2 Prefab variants (when, and when not)
- **Use a variant** for a *kind* that differs by **data/visual only**: `Unit_Scout` (variant of `Unit_Base`, different `UnitDefinition`, thinner capsule), `Building_Barracks`. Team color is **not** a variant — it's applied at runtime from `TeamDefinition`.
- **Don't** make a variant to change behavior via code — behavior comes from components + definitions (OCP). If you're tempted to add a script to a variant, add data to the definition instead.

### 2.3 Nested prefabs (when)
- Nest **reusable sub-assemblies**: `SelectionRingView`, `WorldHealthBar`, a VFX socket, a `MMF_Player` feedback host. Edit the nested prefab once → all users update.
- Keep nesting shallow (1–2 levels). Deep nesting hurts merge clarity and override reasoning.

### 2.4 Overrides — what to apply vs leave
- **Apply to base** only structural/shared changes (added a component every unit needs).
- **Leave as instance override** anything scene- or instance-specific: this spawn's `teamId`, this zone's `radius`, a position. Never "Apply All" instance transforms/team ids back to the base.
- Review rule: a base prefab PR should contain **intended** applies only; blue override bars in a committed scene are fine if instance-specific, suspicious if structural.

### 2.5 Naming, folders, materials, colliders
- Naming: `PascalCase`, family-prefixed: `Unit_Base`, `Unit_Scout`, `Building_Barracks`, `UI_SelectionPanel`, `VFX_MoveMarker`.
- Folder = family: `Prefabs/Units`, `Prefabs/Buildings`, `Prefabs/UI`, `Prefabs/VFX`, `Prefabs/Map`, `Prefabs/Core`.
- **Materials are shared assets** in `Materials/` (Team0..Team3 + `Placeholder_Grey`). Never create per-object material instances in the editor; team color is applied at runtime via `MaterialPropertyBlock` in `TeamColorApplier` (no batching break, no material leak).
- Colliders: units = capsule collider sized to mesh; buildings = box; capture zones = trigger sphere/box matching radius. Keep them simple for cheap physics.
- **VFX sockets**: empty child transforms on base prefabs (`Socket_Muzzle`, `Socket_Center`) so feedback/VFX have stable attach points independent of art.

### 2.6 Placeholder art policy
Primitives only (Cube/Capsule/Cylinder/Plane/Quad). No imported meshes, no textures beyond flat colors, no animation controllers. When real art arrives later it swaps the **mesh under the base prefab** — architecture unchanged.

---

## 3. Authoring Workflows for Non-Programmers (no code)

### 3.1 Create a new unit
1. `ScriptableObjects/Units` → right-click → Create → RTS Lab → **Unit Definition**. Fill `maxHealth`, `moveSpeed`, attack fields, `cost`.
2. `Prefabs/Units` → duplicate `Unit_Base` → **Create Prefab Variant** → name `Unit_<Kind>`.
3. On the variant's `UnitAuthoring`, set `definition` to your new asset. Adjust the capsule mesh scale for silhouette only.
4. Set `definition.prefab` to this variant (so the factory can spawn it).
5. Test via **SpawnDebugPanel** (pick team, click Spawn). Done — no code.

### 3.2 Create a new building
1. Create a **Building Definition** (set `producesUnit`, `productionInterval`, `spawnOffset`).
2. Variant of `Building_Base` → `Building_<Kind>`; set `BuildingAuthoring.definition`, place a child `SpawnPoint` transform.
3. Test in a map with SpawnDebugPanel / by pressing Play.

### 3.3 Create a new map scene
1. Duplicate `Scenes/Maps/10_Map_Arena_01` → rename `1X_Map_<Name>`.
2. Keep the `MapLifetimeScope`, `MapContext`, terrain plane. **Do not** add a camera, light, or HUD (those are global).
3. Lay out `SpawnPointAuthoring` (assign `TeamId` + role), `CaptureZone` instances, starting `Building`/`Unit` instances.
4. Add/adjust a **NavMeshSurface** on the plane → **Bake**.
5. Create a **Map Definition** SO (`sceneName`, `teamSetup`, `objectives`, `cameraBounds`); reference it from `MapContext`.
6. Register the scene name in the map list used by `SceneControlPanel`. Test by loading it via the debug panel — never by editing `00_Bootstrap`.

### 3.4 Create a new capture zone
1. In a map, drop `Prefabs/Map/CaptureZone_Base`.
2. Set `CaptureZoneAuthoring.owningTeam`, `radius`, `captureSeconds`. The trigger + world UI are already wired.

### 3.5 Create a new FEEL feedback (tech artist)
1. `Prefabs/VFX` → new prefab hosting an `MMF_Player`; build the feel (scale/flash/sound) — primitives/particles only.
2. `ScriptableObjects/Feedback` → **Feedback Definition**: pick the `FeedbackId`, assign the prefab, set `poolPrewarm`.
3. Add it to `FeedbackLibrary`. It now plays wherever that `FeedbackId` is triggered — **no code**.

### 3.6 Create a new material / team color variant
1. Duplicate `Materials/Placeholder_Grey` → `Team<N>` → set base color only.
2. Reference it from the matching `TeamDefinition.color` (color drives runtime; the material asset is the design source of truth).

### 3.7 Test a map without breaking Bootstrap
- Never Play directly from a map scene expecting services — they come from `00_Bootstrap`.
- Use the **debug boot**: Play `00_Bootstrap`, then use `SceneControlPanel` to load your map. (Optional: an editor "Play from map X" tool can auto-load Bootstrap first.)

---

## 4. Performance & Optimization Checklist
- **No `FindObjectOfType`, no `GameObject.Find`, no singletons** — resolve via DI, locate map objects via `IMapContext`.
- **Events over polling**: use SignalBus; avoid `Update` that checks state every frame. Prefer no-`Update` components; where needed, use `ITickable` on services rather than dozens of MonoBehaviour `Update`s.
- **Selection/AI queries**: iterate the registered-units list, not `Physics.OverlapX`/scene searches. No per-frame allocations (reuse buffers, avoid LINQ in hot paths — LINQ fine in cold paths).
- **Reuse materials**; team color via `MaterialPropertyBlock` (keeps SRP batching, no material instances).
- **Pool transient objects** (markers, VFX, projectiles, damage numbers) via `IPoolService`.
- **NavMeshAgent cap** for the prototype (e.g. ≤ ~60 agents/map); AI on intervals, not per-frame.
- **World-space UI**: batch updates, few canvases, mark static UI; avoid per-frame canvas rebuilds (only update a health bar when health changes — signal-driven).
- **Physics**: capture zones use bounded trigger colliders; avoid unbounded `OverlapSphere` loops.
- **Milestones**: Profiler + Stats window + Frame Debugger checks at each week's perf pass; watch draw calls (batching), GC alloc/frame (target ~0 in steady state), agent count.
- **Scene cleanup**: unloading a map disposes its `MapLifetimeScope`; verify no leaked objects/among `DontDestroyOnLoad` after a transition.
- **Disable unused components**; strip debug overlays from builds (Debug asmdef excluded or guarded).

## 5. Debug Tools (from `RTSLab.Debug`)
- `TeamDebugger` — teams, relations, controllable flags overlay.
- `SelectionDebugger` — live selection contents.
- `CommandDebugger` — last N commands issued.
- `SceneControlPanel` — buttons to load/unload each map (the sanctioned way to test maps).
- `SpawnDebugPanel` — spawn a unit for a chosen team at cursor.
- `CaptureZoneDebugView` — per-zone owner/progress readout.
- `FpsOverlay` — fps + ms/frame.
- `MapGizmos` — gizmos for map bounds, spawn points, attack ranges, capture radii (Scene view, non-programmer friendly for layout).
