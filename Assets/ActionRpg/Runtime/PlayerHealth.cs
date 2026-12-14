using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 3;
        [SerializeField] private int currentHealth = 3;

        private CharacterMotor motor;
        private GroundAttack groundAttack;
        private TargetLock targetLock;

        public CharacterController Hurtbox { get; private set; }
        public Vector3 AimPoint => transform.TransformPoint(Hurtbox.center);
        public bool IsAlive => isActiveAndEnabled && currentHealth > 0;

        private void Awake()
        {
            currentHealth = maxHealth;
            Hurtbox = GetComponent<CharacterController>();
            motor = GetComponent<CharacterMotor>();
            groundAttack = GetComponent<GroundAttack>();
            targetLock = GetComponent<TargetLock>();
        }

        public void TakeHit(int damage)
        {
            if (!IsAlive || damage <= 0)
                return;

            currentHealth = Mathf.Max(0, currentHealth - damage);
            if (currentHealth > 0)
                return;

            if (motor != null)
                motor.enabled = false;
            if (groundAttack != null)
                groundAttack.enabled = false;
            if (targetLock != null)
                targetLock.enabled = false;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            GUI.Box(new Rect(16f, 16f, 108f, 30f), $"Vida  {currentHealth}/{maxHealth}");
            if (currentHealth == 0)
            {
                GUI.Box(new Rect((Screen.width - 280f) * 0.5f, (Screen.height - 62f) * 0.5f, 280f, 62f),
                    "Derrota\nReiniciá el modo Play para volver a intentar.");
            }
        }
    }
}
