using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Combat
{
    public readonly struct DamagePayload
    {
        public DamagePayload(GameObject source, float amount, Vector3 hitPoint, Vector3 knockback)
        {
            Source = source;
            Amount = amount;
            HitPoint = hitPoint;
            Knockback = knockback;
        }

        public GameObject Source { get; }
        public float Amount { get; }
        public Vector3 HitPoint { get; }
        public Vector3 Knockback { get; }
    }
}

