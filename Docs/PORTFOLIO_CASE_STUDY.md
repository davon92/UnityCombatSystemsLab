# Portfolio Case Study Draft

## Unity Combat Systems Lab

Role: Gameplay Programmer

Engine: Unity 6.3 LTS

Language: C#

## Summary

`Unity Combat Systems Lab` is a compact gameplay programming portfolio project built to demonstrate Unity/C# combat systems, responsive game feel, data-driven tuning, enemy behavior, object pooling, and profiler-aware iteration.

## Engineering Focus

- Build combat as composable components instead of a single large player script.
- Use ScriptableObjects for designer-facing ability tuning.
- Keep enemy behavior readable through explicit states.
- Route all damage through a single payload structure.
- Add debug visibility early so behavior can be tuned and explained.
- Add pooling/profiling before scaling up effects or projectiles.

## Planned Demo Beats

- Player dashes into range, attacks, and applies damage/knockback.
- Enemy transitions from idle to chase to attack.
- Hit reaction and cooldowns are visible.
- Debug overlay shows health, cooldown, and current enemy state.
- Profiler notes document frame time and allocation fixes.

## Next Production Refactors

- Replace prototype input with Unity Input System actions.
- Add animation events for attack windows.
- Add ability tags and cancel rules.
- Add Netcode for GameObjects proof for server-authoritative damage.
- Add editor tooling for ability validation and batch tuning.

