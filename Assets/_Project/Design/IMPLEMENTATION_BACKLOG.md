# Implementation Backlog

## Phase 1: Local Combat Loop

- Create a test arena scene.
- Add a player using `TopDownCharacterMotor`.
- Add one `AbilityDefinition` asset for a melee attack.
- Wire `CombatController` to execute the ability.
- Add one enemy with `HealthComponent`.
- Add clear hit feedback: color flash, knockback, hitstop, or sound.

## Phase 2: Enemy Behavior

- Add `SimpleEnemyStateMachine` to an enemy prefab.
- Tune idle, chase, attack, and retreat distances.
- Show current state through `RuntimeDebugOverlay`.
- Add hit-stun or death behavior.

## Phase 3: Performance And Tools

- Add pooled impact effects through `ComponentPool`.
- Run Unity Profiler while attacking repeatedly.
- Document GC allocation fixes in README.
- Add a simple editor validation pass for missing references.

## Phase 4: Networking Slice

- Add Unity Netcode for GameObjects only after the local loop feels solid.
- Replicate health/damage or one attack activation.
- Document authority decisions and client/server state ownership.

