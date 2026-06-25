using System;
using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Combat
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        public event Action<DamagePayload> Damaged;
        public event Action<DamagePayload> Died;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public bool IsDead => CurrentHealth <= 0f;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void ApplyDamage(DamagePayload payload)
        {
            if (IsDead || payload.Amount <= 0f)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - payload.Amount);
            Damaged?.Invoke(payload);

            if (IsDead)
            {
                Died?.Invoke(payload);
            }
        }
    }
}

