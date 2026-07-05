# Team Tasks — Modeler & Tech Artist (single source of truth)

> **This is the ONE task file for the two non-programmers.** It replaces the old per-ticket backlog and the Week-1/Week-2 setup runbooks (their steps are folded in here). Strategy stays in `04_FourWeek_Plan.md`; architecture in `00`–`02`; the built-code inventory in `01 → BUILT STATUS`.
>
> All Week 1 + Week 2 **code is done and compiling** — these are the **Unity authoring** tasks. Each is JIRA-ready: owner, week, estimate, dependencies, click-by-click steps, acceptance criteria (Definition of Done).
>
> **IDs:** `A#` = Tech Artist · `M#` = Modeler · `L#` = Lead (code, listed at the end for context). Do your lane in number order; cross-lane dependencies are called out. Story points ≈ ½ day for a Unity-new person.
>
> **Global DoD (every task):** work on a `content/*` branch, PR opened, **no Console errors on Play**, the Lead opened the scene/prefab and confirmed the acceptance criteria.

---

## 🎨 TECH ARTIST — your lane
*Camera, lighting, materials, and visual prefabs. (Weeks 3–4 add FEEL feedbacks + UI — not yet.)*

### A1 · Team color materials  ·  Week 1 · 1 pt · deps: none
Team tint is applied **at runtime** from `TeamDefinition.Color` (via a MaterialPropertyBlock on `_BaseColor`). So you only need one shared URP Lit material — do **not** hand-paint per-team materials.
**Steps**
1. In `Assets/_RTS_Lab/Materials/`, create a **URP Lit** material `Placeholder_Grey` (mid-grey base color).
2. It will be assigned to the unit/zone prefabs (A3, M2). Nothing else to tint.
**Acceptance criteria**
- [ ] One shared URP Lit material exists in `Materials/`.
- [ ] No per-team hand-tinted materials (tint is runtime).

### A2 · Camera rig + lighting in `00_Bootstrap`  ·  Week 1 · 2 pts · deps: none
**Steps**
1. Open `Scenes/Global/00_Bootstrap` (create it if missing). Add a **Directional Light**.
2. Create an empty GameObject `CameraRig` at (0,0,0); Add Component → **RtsCameraController**.
3. As a **child** of CameraRig, add the **Main Camera** (URP). Set its local position ≈ (0, 15, −12) and rotation ≈ (50, 0, 0) so it looks down at the ground.
4. On `RtsCameraController`, drag the child Camera into the **Cam** field.
5. Add an empty GameObject with a **BoxSelectionView** component (anywhere in this scene).
6. Save.
**Acceptance criteria**
- [ ] `00_Bootstrap` has a directional light, a CameraRig (RtsCameraController + child Camera assigned to **Cam**), and a BoxSelectionView.
- [ ] In Play, WASD pans and the scroll wheel zooms (once the Lead has wired the scope — L1).

### A3 · Build the `CaptureZone_Base` prefab  ·  Week 2 · 3 pts · deps: A1
**Steps**
1. Create an empty root GameObject `CaptureZone_Base` (this holds the logic).
2. Add a **child disc**: a flattened **Cylinder** (scale ≈ 4, 0.05, 4) or a Quad, with a **MeshRenderer** using the `Placeholder_Grey` URP Lit material. *This is the marker — its color is set at runtime to the owner's team; don't hand-tint it.*
3. On the **root**: Add Component → **Sphere Collider**. (Its `Is Trigger` and `Radius` are set automatically from the authoring values — don't toggle them yourself.)
4. On the **root**: Add Component → **CaptureZoneAuthoring**. Set **Owning Team Index** (e.g. 3 = Neutral), **Radius** (e.g. 4), **Capture Seconds** (e.g. 3).
5. On the **root**: Add Component → **CaptureZoneController**. Drag the child disc's Renderer into the **Marker** field (optional — it auto-finds a child Renderer otherwise).
6. Save into `Prefabs/Map/`.
**Acceptance criteria**
- [ ] `CaptureZone_Base` = root (SphereCollider + CaptureZoneAuthoring + CaptureZoneController) + child disc (URP Lit Renderer).
- [ ] Authoring values set; Marker assigned or a child Renderer present.
- [ ] (Verified later in M5) the disc recolors to the owner and fills when a unit stands in it.

---

## 🧱 MODELER — your lane
*Data assets, prefabs, maps, and scene population. (These are also your prefab/scene/Git learning.)*

### M1 · Create the ScriptableObjects  ·  Week 1 · 2 pts · deps: none
**Steps**
1. In `ScriptableObjects/Teams/`, right-click → Create → **RTS Lab → Team Definition**. Make four: `Team0_Player`, `Team1_EnemyA`, `Team2_EnemyB`, `Team3_Neutral`.
2. On each set **Team Index** (0,1,2,3) and a distinct **Color**. Tick **Is Player Controlled** on `Team0_Player` **only** (any team left unticked becomes AI-controlled).
3. Create → **RTS Lab → Team Setup** → `TeamSetup_Default`. Drag all four into **Teams**. Leave **Overrides** empty (everyone hostile) for now.
4. In `ScriptableObjects/Units/`, Create → **RTS Lab → Unit Definition** → `Unit_Soldier`. Set **Max Health** 100, **Move Speed** 3.5. Leave **Prefab** empty (set in M2).
**Acceptance criteria**
- [ ] 4 Team Definitions (indices 0–3); only Team0 is player-controlled.
- [ ] `TeamSetup_Default` lists all 4 teams. `Unit_Soldier` exists.

### M2 · Build the `Unit_Base` prefab  ·  Week 1 · 3 pts · deps: M1
**Steps**
1. `GameObject → 3D Object → Capsule`, rename `Unit_Base`. Keep its **Capsule Collider**.
2. Add Component → **Nav Mesh Agent**.
3. Add Component → **Rigidbody**; set **Is Kinematic = true**, **Use Gravity = false**. *(Required so Week-2 capture triggers detect the unit — add it now.)*
4. Add these components (root): **TeamComponent** (Team Index 0), **TeamColorApplier** (leave Renderers empty — auto-fills), **HealthComponent**, **UnitMovement**, **UnitCommandReceiver**, **UnitController**, **UnitAuthoring** (drag `Unit_Soldier` into **Definition**), **SelectableComponent**.
5. Selection ring: create a child **Cylinder**, scale ≈ (1.2, 0.02, 1.2) at the feet; add **SelectionRingView**; drag the ring GameObject into its **Ring Object** field; set the ring **inactive**.
6. On the capsule's **SelectableComponent**, drag the ring's **SelectionRingView** into **Ring**.
7. Assign the `Placeholder_Grey` material (A1) to the capsule's MeshRenderer.
8. Drag `Unit_Base` into `Prefabs/Units/`. Delete the scene instance. Open `Unit_Soldier` and set its **Prefab** to `Unit_Base`.
**Acceptance criteria**
- [ ] `Unit_Base` prefab has all 8 scripts + NavMeshAgent + kinematic Rigidbody + Capsule Collider + ring child.
- [ ] `Unit_Soldier.Prefab` → `Unit_Base`.

### M3 · Build map `10_Map_Arena_01` + bake NavMesh  ·  Week 1 · 3 pts · deps: none
**Steps**
1. New scene in `Scenes/Maps/` → `10_Map_Arena_01`.
2. `GameObject → 3D Object → Plane`, scale ≈ 5 (≈50×50 m) at origin (ground at y=0).
3. Add Component → **Nav Mesh Surface** (AI Navigation) to the plane. Agent Type = Humanoid → **Bake** (blue overlay appears).
4. Do **not** add a camera, light, or HUD (those are global). Save.
**Acceptance criteria**
- [ ] Ground plane at y=0 with a baked NavMesh (blue overlay).
- [ ] No camera/light/HUD in the map scene.

### M4 · Enable attack on units  ·  Week 2 · 2 pts · deps: M2
**Steps**
1. Open `Unit_Base` → Add Component → **UnitAttack** (no fields — stats come from the definition).
2. Confirm the kinematic **Rigidbody** from M2 is present.
3. On `Unit_Soldier`: tick **Has Attack**; set **Attack Range** 2, **Attack Damage** 10, **Attack Cooldown** 1.
**Acceptance criteria**
- [ ] `Unit_Base` has UnitAttack + kinematic Rigidbody; `Unit_Soldier` has Has Attack on with stats.
- [ ] (Verified in L4) right-clicking an enemy makes attackers approach and deal damage; a unit at 0 HP despawns.

### M5 · Populate the map: MapLifetimeScope + zones + enemy units  ·  Week 2 · 3 pts · deps: M3, A3, L3 ✅
**Steps**
1. Open `10_Map_Arena_01`. Add an empty GameObject with a **MapLifetimeScope** component (no fields). *This injects the scene's zones + hand-placed units.*
2. Place 1–3 **CaptureZone_Base** instances around the plane; vary their **Owning Team Index**.
3. Place a few **Unit_Base** instances as enemies: on each instance set **UnitAuthoring → Team Index = 1** (EnemyA), sitting on the NavMesh.
4. Save.
**Acceptance criteria**
- [ ] Map has a MapLifetimeScope, ≥1 capture zone, and ≥2 enemy (team 1) units on the NavMesh.
- [ ] In Play, enemy units are red and start moving (AI) after ~1.5 s; zones recolor to their owner.

### M6 · Objectives + enemy-team setup  ·  Week 2 · 2 pts · deps: M1, L1
**Steps**
1. Create → **RTS Lab → Objective Definition** assets, e.g. `Obj_Capture2` (Type CaptureZones, Target 2) and `Obj_Kill3` (Type DestroyEnemies, Target 3). Add Descriptions.
2. On **ProjectLifetimeScope → Scenario → Objectives**: drop the assets into **Objectives**; set **Player Team Index = 0**. *(Ask the Lead to point you to the ProjectLifetimeScope GameObject.)*
3. Confirm Team1/Team2 have **Is Player Controlled = false** (M1).
**Acceptance criteria**
- [ ] Objectives list populated; Player Team Index = 0.
- [ ] Capturing zones / killing enemies advances progress; Console logs "scenario won" when all complete.

---

## 🔧 LEAD — code gates & blockers (context only; not TA/Modeler work)
- **L1 · Wire `ProjectLifetimeScope` + `BootConfig`** (Week 1) — assign BootConfig / TeamSetup / DebugSpawn on the scope GameObject in `00_Bootstrap`. *Unblocks M6, gates L2.*
- **L2 · Build Settings + Week-1 smoke test** (Week 1 gate) — 00_Bootstrap at index 0; confirm select + move works.
- **L3 · `MapLifetimeScope` scene injection** — ✅ **DONE** (unblocks M5).
- **L4 · Week-2 integration test** (Week 2 gate) — combat + capture + AI + objective win.

---

## Cross-lane dependency map
| Task | Waits on |
|---|---|
| M2 (unit prefab) | M1 (unit definition), A1 (material) |
| A3 (zone prefab) | A1 (material) |
| M5 (populate map) | M3 (map) · A3 (zone prefab) · L3 ✅ |
| M6 (objectives) | M1 · L1 |
| L1 (wire scope) | M1 (SOs) · A2 (camera in scene) |
| L2 / L4 (test gates) | everything in that week |

**Suggested order**
- **Week 1:** M1 → (A1 ‖ A2 ‖ M2 ‖ M3) → L1 → **L2 gate ✅**
- **Week 2:** (A3 ‖ M4) → M5 (needs L3 ✅) ‖ M6 → **L4 gate ✅**

---

## Troubleshooting (both lanes)
| Symptom | Cause / fix |
|---|---|
| Capsules spawn but won't move | NavMesh not baked (M3), or spawn point off the NavMesh |
| Capsules not selectable | Not spawned via the factory, missing Collider, or team isn't player-controlled |
| No team color | Renderer isn't a **URP Lit** material (`_BaseColor`), or TeamColorApplier has no renderers |
| **Zone never captures** | Unit missing a **kinematic Rigidbody** (triggers won't fire) — M2/M4; or `MapLifetimeScope` missing from the map — M5 |
| Zone/enemy units do nothing / null refs | `MapLifetimeScope` not in the map scene (M5) |
| AI idle | Enemy team's **Is Player Controlled** is ticked, or no enemy units placed (M5) |
| Objective never completes | Wrong Type/Target, or Player Team Index ≠ 0 (M6) |
