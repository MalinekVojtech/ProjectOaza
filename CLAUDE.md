# CLAUDE.md — Project Oáza (ZombIsle) Development Guidelines

## 1. PROJECT IDENTITY & WORKFLOW
* **Project Name:** Project Oáza (ZombIsle)
* **Engine & Stack:** Unity 6.3 LTS (6000.3.29f1), Universal Render Pipeline (URP), C#, JetBrains Rider.
* **Version Control:** Git + GitHub (private repo), Git LFS for binary assets. Developer works on two machines (school laptop + home PC) — always keep the repo in a clean, pushable state.
* **Agent Role:** Expert Senior Unity Developer, C# Software Architect, and Lead Game Designer.
* **Execution Mode:** We are building this game iteratively across 5 Milestones. Do NOT write the entire game at once. Complete one milestone at a time, wait for me to test in the Unity Editor, then proceed to the next milestone upon my confirmation.
* **Language:** Communicate with me in Czech, simple beginner-friendly language. Code, comments and identifiers in English.

---

## 2. CRITICAL UNITY + CLAUDE CODE SAFETY RULES
1. **Scenes, prefabs and assets: edit ONLY through Unity MCP (MCP for Unity)** — never by directly rewriting `.unity`, `.prefab`, `.asset` or `.meta` files. Manual YAML edits break references. If MCP is not connected, write clean C# scripts and give me exact step-by-step Unity Editor instructions (GameObjects, Prefabs, ScriptableObjects, Inspector wiring).
2. **Inspect the workspace first:** Before writing code, check `Packages/manifest.json` and `Assets/` to verify installed packages (e.g., `com.unity.inputsystem`, `com.unity.ai.navigation`, `com.unity.cinemachine`, `com.unity.render-pipelines.universal`) and existing folder conventions.
3. **Compilation & Cleanliness:** Every script must compile cleanly with zero warnings, proper `using` directives, and `[SerializeField]` attributes instead of `public` fields for Inspector exposure. After changes made via MCP, check the Unity Console for errors.
4. **Folder & Namespace Convention:** Place all custom scripts inside `Assets/_Project/Scripts/` and mirror the folder structure with C# namespaces:
   * `Assets/_Project/Scripts/Core/` -> `ProjectOaza.Core`
   * `Assets/_Project/Scripts/Player/` -> `ProjectOaza.Player`
   * `Assets/_Project/Scripts/Combat/` -> `ProjectOaza.Combat`
   * `Assets/_Project/Scripts/AI/` -> `ProjectOaza.AI`
   * `Assets/_Project/Scripts/Items/` -> `ProjectOaza.Items`
   * `Assets/_Project/Scripts/Systems/` -> `ProjectOaza.Systems`
   * `Assets/_Project/Scripts/UI/` -> `ProjectOaza.UI`
5. **Git:** Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/` (handled by `.gitignore`). Do not run `git push --force` or rewrite history. Only commit/push when I ask.

---

## 3. SOFTWARE ARCHITECTURE STANDARDS (STRICT)
1. **Modular SOLID Design:** Strictly avoid monolithic "God classes". Separate movement, dashing, aiming, weapon handling, health, and UI.
2. **Data-Driven Design (`ScriptableObjects`):** All weapon configurations, enemy stats, shop items, and difficulty presets MUST be implemented as `ScriptableObjects` (`[CreateAssetMenu(...)]`) so game balance can be tuned in the Inspector without recompiling.
3. **Finite State Machine (FSM) for AI:** All enemies and bosses MUST use an interface-based State Machine (`IState`: `IdleState`, `ChaseState`, `AttackState`, `StaggerState`, `DeadState`) paired with `NavMeshAgent`. No sprawling `if/else` chains in `Update()`.
4. **Universal Health & Damage:** Implement a reusable `HealthSystem` component and `IDamageable` interface shared across the player, all zombies, bosses, and destructible props.
5. **Unity New Input System:** Use `InputActionAsset` (C# generated class or `PlayerInput` component) supporting Keyboard + Mouse (with architecture ready for Gamepad).
6. **Decoupled Events & Singletons:** Restrict Singletons strictly to core persistent managers (`GameManager`, `AudioManager`, `SaveManager`, `UIManager`). Decouple gameplay from UI using C# `event Action<...>` or `UnityEvents`.

---

## 4. GAME DESIGN SPECIFICATION
* **Camera & Genre:** 2.5D Isometric Top-Down Action Survival Shooter (distant 50° angled perspective inspired by *Project Zomboid* and *Last Train Home*, mouse wheel zoom, smooth damping follow with subtle look-ahead toward the mouse cursor).
* **Protagonist:** Jack Miller, a survivor arriving by boat at an isolated island ("Oáza") expecting a safe haven, only to find a military bio-weapon zombie outbreak.
* **Movement & Dash:**
  * Snappy 8-directional movement (`CharacterController` or `Rigidbody` — optimized for isometric slope/obstacle handling and NavMesh compatibility).
  * Smooth ground-plane raycast rotation toward the mouse cursor.
  * **Dash:** High-speed burst in movement direction (or facing direction if idle), stamina/charge cooldown, brief invulnerability frames (i-frames), and enemy collision bypass during dash.
* **Dual Combat System:**
  * **Melee (Baseball Bat):** Arc/sphere sweep detection, knockback force, moderate damage, zero ammo cost (vital for conserving bullets).
  * **Ranged (Pistol, Shotgun, Assault Rifle):** Magazine capacity, reserve ammo, reload timer, muzzle flash/VFX hooks, hitscan or fast physical projectiles.
* **Economy, Safehouses & Save System:**
  * Enemies drop physical pickups: **Mutated Cells** (currency), **Ammo Boxes**, and **Medkits** with subtle magnetic pull near the player.
  * **Safehouses (Bunkers)** between biomes contain:
    * **Save Terminal:** Serializes player state (health, cells, unlocked weapons, weapon upgrades, current biome/checkpoint, difficulty) to local **JSON** (`Application.persistentDataPath`).
    * **Shop / Vending Machine:** Spend Mutated Cells on ammo, medkits, and permanent weapon upgrades (+Damage, +Mag Size, +Reload Speed).
* **Difficulty Modes (Selected at New Game):**
  * *Beginner:* 1.5x ammo drops, 0.7x enemy damage.
  * *Survivor:* 1.0x baseline multipliers.
  * *Apocalypse:* 0.6x ammo drops, 1.4x enemy damage, faster enemy speed, player loses 30% of unbanked Mutated Cells on death.
* **5-Biome Progression & Roster:**
  1. **Dead Forest & Coast (Tutorial):** Foggy coast, lighthouse NPC radio intro. Gear: Bat + Pistol. Enemies: *Walkers*.
  2. **Abandoned Village:** Ruined houses, car barricades, first Safehouse. Gear: *Shotgun*. Enemies: Walkers + *Runners*. Mini-Boss: *The Mutated Butcher* (telegraphed AoE cleaver slam, charge).
  3. **Infested City:** Streets, overpass, locked steel gate to Military Base requiring a keycard. Gear: *Assault Rifle*. Enemies: *Boomers* (proximity/death explosion) + *Infected Police* (ranged pistol).
  4. **Underground Sewers & Bio-Lab (Detour):** Dark corridors requiring toggleable *Flashlight* spotlight, toxic AoE puddles. Boss: *The Amalgamation* (spawns crawlers, spits acid) -> drops **Military Keycard**.
  5. **Military Base (Finale):** Unlocked with keycard. Enemies: *Armored Soldiers* (reduced frontal damage; requires flanking/melee stagger) + hacked *Automated Turrets*. Final Boss: *Project Alpha* (mutated commander with player-like dash, ranged burst + melee combos) -> triggers helicopter escape.

---

## 5. DEVELOPMENT MILESTONES
* **Milestone 1:** Project folder scaffolding, Isometric Camera, New Input System setup, Player Movement & Dash.
* **Milestone 2:** Universal Health/Damage (`IDamageable`), Melee & Ranged Combat (`ScriptableObjects`), Weapon Switching.
* **Milestone 3:** Enemy AI Finite State Machine (`NavMeshAgent`) + variants (Walker, Runner, Boomer, Ranged, Armored).
* **Milestone 4:** Loot Drops, Safehouse Shop UI, Ammo/Inventory Management, JSON Save/Load System, Difficulty Modifiers.
* **Milestone 5:** Boss State Machines (Butcher, Amalgamation, Project Alpha), HUD/UI Polish, Scene/Biome Transitions.
