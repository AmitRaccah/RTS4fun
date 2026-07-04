# Week-1 Slice — Unity Setup Runbook

Goal: from `00_Bootstrap`, load a map additively, and **select + box-select your team's capsules and right-click to move them on a NavMesh**. All code is done and DI-wired; these are the Unity authoring steps (no coding).

> The code can't be exercised until VContainer + UniTask resolve. On first open, Unity pulls them from the OpenUPM scoped registry in `Packages/manifest.json` — allow it and wait for compile. Expect **zero** compile errors.

---

## 1. Create the ScriptableObjects (`Assets/_RTS_Lab/ScriptableObjects/`)

**Teams** (`.../Teams/`) — right-click → Create → **RTS Lab → Team Definition**, make 4:
| Asset | Team Index | Is Player Controlled | Color |
|---|---|---|---|
| `Team0_Player` | 0 | ✅ | e.g. blue |
| `Team1_EnemyA` | 1 | ⬜ | red |
| `Team2_EnemyB` | 2 | ⬜ | yellow |
| `Team3_Neutral` | 3 | ⬜ | grey |

Create → **RTS Lab → Team Setup** → `TeamSetup_Default`. Drag all 4 into **Teams**. Add **Overrides** only for non-default relations (default is Enemy). For now you can leave Overrides empty (everyone hostile) — or add `teamA=0, teamB=3, relation=Neutral`.

**Unit** (`.../Units/`) — Create → **RTS Lab → Unit Definition** → `Unit_Soldier`. Set Max Health 100, Move Speed 3.5. Leave `Prefab` empty for now (you'll assign it in step 2).

---

## 2. Build the unit prefab (`Assets/_RTS_Lab/Prefabs/Units/Unit_Base.prefab`)

1. `GameObject → 3D Object → Capsule` (keeps its **CapsuleCollider** — needed for click raycasts). Rename `Unit_Base`.
2. **Add Component → Nav Mesh Agent** (required by movement).
3. Add these scripts (all on the capsule root):
   - **TeamComponent** — set Team Index 0 (only matters for scene-placed units)
   - **TeamColorApplier** — leave Renderers empty (auto-collects the capsule's MeshRenderer)
   - **HealthComponent**, **UnitMovement**, **UnitCommandReceiver**, **UnitController**
   - **UnitAuthoring** — drag `Unit_Soldier` into **Definition**
4. **Selection ring** (child): create a small flattened **Cylinder** as a child at the capsule's feet (scale ~1.2, 0.02, 1.2). Add a **SelectionRingView** to it, drag the ring GameObject into its **Ring Object** field. Set the ring inactive by default (it toggles on select).
5. On the capsule's **SelectableComponent** → drag the ring's `SelectionRingView` into **Ring**.
   - (Add `SelectableComponent` to the capsule root if not yet added.)
6. Drag `Unit_Base` into `Prefabs/Units/` to make it a prefab. **Delete the scene instance.**
7. Open `Unit_Soldier` (UnitDefinition) → set its **Prefab** to `Unit_Base`.

> Material: the capsule's default material must be a **URP Lit** material (has `_BaseColor`) for team tint to show. The URP template's default works.

---

## 3. Create the scenes (`Assets/_RTS_Lab/Scenes/`)

**`Maps/10_Map_Arena_01.unity`:**
1. `GameObject → 3D Object → Plane`, scale ~5 (50×50m), at origin. This is the ground (y=0).
2. Add a **NavMeshSurface** component (AI Navigation) to the plane (or an empty). Agent Type = Humanoid. Click **Bake**. A blue NavMesh overlay should cover the plane.
3. Save.

**`Global/00_Bootstrap.unity`:**
1. **Directional Light** (so you can see).
2. **Camera rig:** empty GameObject `CameraRig` at origin → add **RtsCameraController**. As a **child**, add your **Main Camera** (URP), local position ~ `(0, 15, -12)`, rotation ~ `(50, 0, 0)` looking down. Drag the child camera into `RtsCameraController → Cam`. (Perspective: zoomMin/Max = camera height range; defaults 8–40 are fine.)
3. **BoxSelectionView:** add to any GameObject (e.g. the CameraRig).
4. **ProjectLifetimeScope:** empty GameObject `ProjectLifetimeScope` → add the **ProjectLifetimeScope** component. Wire:
   - **Boot Config** → your `BootConfig` asset (create one via Create → RTS Lab → Boot Config; set **Global Scenes** empty, **First Map Scene** = `10_Map_Arena_01`).
   - **Team Setup** → `TeamSetup_Default`.
   - **Debug Spawn** → **Unit** = `Unit_Soldier`, Team Index 0, Count 5, Spacing 2, Origin `(0,0,0)`.
5. Save.

---

## 4. Build Settings
`File → Build Settings` → Add Open Scenes. Ensure **`00_Bootstrap` is index 0**, and `10_Map_Arena_01` is included. (Scenes loaded by name must be in this list.)

---

## 5. Play (open `00_Bootstrap`, press Play)
Expected Console:
```
Bootstrapping: loading global scenes.
Bootstrapping: loading first map '10_Map_Arena_01'.
Bootstrapping complete.
DebugSpawnService: spawned 5 unit(s) for team 0 on '10_Map_Arena_01'.
```
You should see 5 blue capsules on the plane. Test:
- **WASD / scroll** → camera pans / zooms.
- **Left-click a capsule** → its ring appears (selected).
- **Left-drag** → box-selects multiple of your capsules.
- **Right-click the ground** → selected capsules path to the point via NavMesh.
- **Escape** → clears selection.
- Enemy-team capsules (if you spawn any at teamIndex 1) are **not** selectable — the team rule blocks them.

---

## 6. Troubleshooting
| Symptom | Cause / fix |
|---|---|
| Compile errors on open | Packages still resolving — wait, or check Package Manager shows VContainer 1.19 + UniTask 2.5.11 |
| `RegisterComponentInHierarchy` / no `ICameraService` | The camera rig with `RtsCameraController` must be **in 00_Bootstrap** (same scene as the scope) |
| Capsules spawn but won't move | NavMesh not baked on the map, or spawn Origin is off the NavMesh — re-bake the NavMeshSurface, keep Origin near plane center |
| Capsules not selectable | Not spawned via the factory (must be — DebugSpawnService uses it), missing Collider, or their team isn't Player-controlled |
| No team color | Renderer material isn't URP Lit (`_BaseColor`), or TeamColorApplier has no renderers |
| Nothing spawns | `Debug Spawn → Unit` is empty, or `UnitDefinition.Prefab` isn't set |

---

## What this proves
DI container + additive scene load + typed signals + team system + selection rules + NavMesh movement + object pooling + factory injection — all working through clean interfaces, from placeholder primitives, with no cross-scene references. That's the Week-1 architectural spine; Weeks 2–4 (combat, capture, buildings, FEEL, UI, AI) build on exactly these seams.
