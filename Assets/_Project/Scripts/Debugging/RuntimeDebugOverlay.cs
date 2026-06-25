using DavonAllen.CombatSystemsLab.AI;
using DavonAllen.CombatSystemsLab.Combat;
using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Debugging
{
    public sealed class RuntimeDebugOverlay : MonoBehaviour
    {
        [SerializeField] private HealthComponent observedHealth;
        [SerializeField] private CombatController observedCombat;
        [SerializeField] private SimpleEnemyStateMachine observedEnemy;

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(12f, 12f, 320f, 140f), GUI.skin.box);
            GUILayout.Label("Unity Combat Systems Lab");

            if (observedHealth != null)
            {
                GUILayout.Label($"Health: {observedHealth.CurrentHealth:0}/{observedHealth.MaxHealth:0}");
            }

            if (observedCombat != null)
            {
                GUILayout.Label($"Primary Ready: {observedCombat.CanUsePrimary}");
                GUILayout.Label($"Cooldown: {observedCombat.CooldownRemaining:0.00}s");
            }

            if (observedEnemy != null)
            {
                GUILayout.Label($"Enemy State: {observedEnemy.CurrentState}");
            }

            GUILayout.EndArea();
        }
    }
}

