# Week-2 Setup Addendum (combat · capture · economy · objectives · AI)

Builds on `Setup_Week1_Slice.md`. All Week-2 code is written and DI-wired; these are the Unity authoring steps (students do these). New systems: units fight, capture zones flip ownership, a placeholder economy, an objective tracker with win condition, and a scripted AI opponent.

---

## 1. Unit prefab — two additions
On your existing unit prefab (`Unit_Base`):
1. **Add Component → `UnitAttack`.** No fields to set — stats come from the `UnitDefinition`. Safe to add to every unit; it stays inert if the definition has `Has Attack` off.
2. **Add Component → Rigidbody**, set **Is Kinematic = true**, **Use Gravity = false.**
   > Why: units move via `NavMeshAgent` (transform, not physics). Unity only raises `OnTriggerEnter/Exit` when **at least one** of the two colliders has a Rigidbody. Without this, capture zones never detect units. Kinematic = the agent still drives movement; the Rigidbody just enables trigger events.

On the `UnitDefinition` asset: tick **Has Attack**, set **Attack Range / Damage / Cooldown** (under "Attack (optional)").

## 2. Capture-zone prefab (`Prefabs/Map/CaptureZone_Base`)
1. Empty root GameObject (carries the logic).
2. Child **disc** (a flattened Cylinder or a Quad) with a **MeshRenderer** using a **URP Lit** material — this is the marker; its `_BaseColor` is recolored to the owner's team color at runtime (don't hand-tint).
3. On the **root**: add a **`SphereCollider`** (its `isTrigger` + `radius` are set automatically from the authoring values).
4. On the root: **`CaptureZoneAuthoring`** — set **Owning Team Index** (0 Player · 1 EnemyA · 2 EnemyB · 3 Neutral), **Radius**, **Capture Seconds**.
5. On the root: **`CaptureZoneController`** — drag the child disc's Renderer into **Marker** (optional; auto-finds a child Renderer otherwise).
6. Place 1–3 instances in the map scene.

## 3. Map scene — add the MapLifetimeScope
Capture zones (and any hand-placed units) are **scene objects that need DI injection**. Add one **`MapLifetimeScope`** component to an empty GameObject in each map scene (e.g. `10_Map_Arena_01`). No fields. It auto-parents to the root scope (the scene loader already wraps map loads in `EnqueueParent`) and injects the scene's zones + units when the map loads.

> Factory/debug-spawned units are injected automatically by the pool — the `MapLifetimeScope` is only for objects you place by hand in the scene.

## 4. Objectives (on ProjectLifetimeScope, in 00_Bootstrap)
1. Create objective assets: **Create → RTS Lab → Objective Definition**. Set **Type** (CaptureZones / DestroyEnemies / SpawnUnits / SurviveSeconds), **Target Count** (or **Target Seconds**), **Description**.
2. Select the **ProjectLifetimeScope** GameObject → **Scenario → Objectives → Objectives** → drop your assets in.
3. Set **Player Team Index = 0.**
Win = all objectives complete (watch the Console for "scenario won"; `GameEndedSignal` fires — UI comes next batch).

## 5. Teams & the AI opponent
- The **AI drives every team whose `TeamDefinition` has `Is Player Controlled` UNCHECKED** — no per-team setup needed. Make sure Team1/Team2 are in your `TeamSetup` and unchecked.
- Give the AI something to command: place a few **enemy units** in the map (a `Unit_Base` instance with `UnitAuthoring → Team Index = 1`), or extend the debug spawner. The `MapLifetimeScope` injects and self-announces them, so the registry/AI/objectives track them.
- Relations default to Enemy; add **Overrides** on the TeamSetup for Neutral/Ally.

---

## Test (Play from 00_Bootstrap)
- Debug-spawned blue player units + scene-placed red enemy units appear on the baked NavMesh.
- **AI**: every ~1.5s, idle enemy units head to the nearest zone they don't own; nearby enemies get attacked.
- **Combat**: right-click an enemy with your selection → your units approach and attack on cooldown; health drops; a unit at 0 HP dies and despawns to the pool.
- **Capture**: park your units in a zone with no enemies present → progress fills, the disc flips to your color, you gain **+50** resources (`ResourcesChangedSignal`). Contested (both teams inside) = progress decays.
- **Objectives**: capture/kill/spawn counts advance; when all complete, Console logs the win.

## Troubleshooting
| Symptom | Fix |
|---|---|
| Zone never captures | Unit missing a **kinematic Rigidbody** (triggers won't fire); or zone not injected → add `MapLifetimeScope` to the map |
| Zone/enemy units do nothing / null refs | `MapLifetimeScope` missing from the map scene |
| AI idle | Enemy team's `Is Player Controlled` is ticked, or there are no enemy units in the map |
| Units never attack | `UnitAttack` not on the prefab, or `Has Attack` off / range 0 on the definition |
| Objective never completes | Objective's `Type`/`Target` wrong, or Player Team Index ≠ your player team |
