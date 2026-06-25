using System.Collections;
using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Combat
{
    public sealed class CombatController : MonoBehaviour
    {
        [SerializeField] private AbilityDefinition primaryAbility;
        [SerializeField] private LayerMask hittableLayers = ~0;
        [SerializeField] private Transform aimOrigin;

        private float nextReadyTime;
        private bool isCommitted;

        public bool CanUsePrimary => primaryAbility != null && !isCommitted && Time.time >= nextReadyTime;
        public float CooldownRemaining => Mathf.Max(0f, nextReadyTime - Time.time);

        private void Reset()
        {
            aimOrigin = transform;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryUsePrimary();
            }
        }

        public bool TryUsePrimary()
        {
            if (!CanUsePrimary)
            {
                return false;
            }

            StartCoroutine(ExecuteAbility(primaryAbility));
            return true;
        }

        private IEnumerator ExecuteAbility(AbilityDefinition ability)
        {
            isCommitted = true;
            nextReadyTime = Time.time + ability.cooldown;

            yield return new WaitForSeconds(ability.startupSeconds);
            ApplyHit(ability);
            yield return new WaitForSeconds(ability.activeSeconds + ability.recoverySeconds);

            isCommitted = false;
        }

        private void ApplyHit(AbilityDefinition ability)
        {
            Transform origin = aimOrigin != null ? aimOrigin : transform;
            Vector3 center = origin.position + origin.forward * ability.range;
            Collider[] hits = Physics.OverlapSphere(center, ability.radius, hittableLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].transform == transform)
                {
                    continue;
                }

                if (!hits[i].TryGetComponent(out HealthComponent health))
                {
                    continue;
                }

                Vector3 direction = (hits[i].transform.position - transform.position).normalized;
                DamagePayload payload = new DamagePayload(
                    gameObject,
                    ability.damage,
                    hits[i].ClosestPoint(center),
                    direction * ability.knockbackForce);

                health.ApplyDamage(payload);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (primaryAbility == null)
            {
                return;
            }

            Transform origin = aimOrigin != null ? aimOrigin : transform;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(origin.position + origin.forward * primaryAbility.range, primaryAbility.radius);
        }
    }
}

