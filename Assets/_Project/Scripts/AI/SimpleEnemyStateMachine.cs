using DavonAllen.CombatSystemsLab.Combat;
using UnityEngine;

namespace DavonAllen.CombatSystemsLab.AI
{
    [RequireComponent(typeof(HealthComponent))]
    public sealed class SimpleEnemyStateMachine : MonoBehaviour
    {
        public enum EnemyState
        {
            Idle,
            Chase,
            Attack,
            Retreat,
            Dead
        }

        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float moveSpeed = 3.5f;
        [SerializeField, Min(0f)] private float detectionRange = 9f;
        [SerializeField, Min(0f)] private float attackRange = 1.8f;
        [SerializeField, Range(0f, 1f)] private float retreatHealthPercent = 0.25f;
        [SerializeField, Min(0f)] private float retreatDistance = 5f;
        [SerializeField] private CombatController combatController;

        private HealthComponent health;

        public EnemyState CurrentState { get; private set; }

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.Died -= OnDied;
            }
        }

        private void Update()
        {
            if (CurrentState == EnemyState.Dead || target == null)
            {
                return;
            }

            float distance = Vector3.Distance(transform.position, target.position);
            float healthPercent = health.CurrentHealth / health.MaxHealth;

            if (healthPercent <= retreatHealthPercent && distance < retreatDistance)
            {
                SetState(EnemyState.Retreat);
                MoveAwayFromTarget();
                return;
            }

            if (distance <= attackRange)
            {
                SetState(EnemyState.Attack);
                FaceTarget();
                combatController?.TryUsePrimary();
                return;
            }

            if (distance <= detectionRange)
            {
                SetState(EnemyState.Chase);
                MoveTowardTarget();
                return;
            }

            SetState(EnemyState.Idle);
        }

        private void MoveTowardTarget()
        {
            Vector3 direction = (target.position - transform.position).normalized;
            Move(direction);
        }

        private void MoveAwayFromTarget()
        {
            Vector3 direction = (transform.position - target.position).normalized;
            Move(direction);
        }

        private void Move(Vector3 direction)
        {
            direction.y = 0f;
            transform.position += direction * (moveSpeed * Time.deltaTime);

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }
        }

        private void FaceTarget()
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        private void SetState(EnemyState nextState)
        {
            CurrentState = nextState;
        }

        private void OnDied(DamagePayload payload)
        {
            SetState(EnemyState.Dead);
            enabled = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}

