using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Combat
{
    [CreateAssetMenu(menuName = "Combat Systems Lab/Ability Definition", fileName = "NewAbilityDefinition")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [Header("Timing")]
        [Min(0f)] public float cooldown = 0.35f;
        [Min(0f)] public float startupSeconds = 0.08f;
        [Min(0f)] public float activeSeconds = 0.12f;
        [Min(0f)] public float recoverySeconds = 0.18f;

        [Header("Hit")]
        [Min(0f)] public float damage = 25f;
        [Min(0f)] public float range = 1.75f;
        [Min(0f)] public float radius = 0.65f;
        [Min(0f)] public float knockbackForce = 8f;
        [Min(0f)] public float hitstopSeconds = 0.04f;

        public float TotalCommitmentSeconds => startupSeconds + activeSeconds + recoverySeconds;
    }
}

