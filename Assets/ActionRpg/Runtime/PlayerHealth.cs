using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 3;
        [SerializeField] private int currentHealth = 3;
        [SerializeField, Min(0f)] private float hitStunDuration = 0.30f;

        private CharacterMotor motor;
        private GroundAttack groundAttack;
        private GroundDodge dodge;
        private GroundGuard guard;
        private TargetLock targetLock;
        private string defenseMessage;
        private double defenseMessageUntil;
        private double stunnedUntil;

        public CharacterController Hurtbox { get; private set; }
        public Vector3 AimPoint => transform.TransformPoint(Hurtbox.center);
        public bool IsAlive => isActiveAndEnabled && currentHealth > 0;
        internal bool IsStunned => IsAlive && Time.timeAsDouble < stunnedUntil;

        private void Awake()
        {
            currentHealth = maxHealth;
            Hurtbox = GetComponent<CharacterController>();
            motor = GetComponent<CharacterMotor>();
            groundAttack = GetComponent<GroundAttack>();
            dodge = GetComponent<GroundDodge>();
            guard = GetComponent<GroundGuard>();
            targetLock = GetComponent<TargetLock>();
        }

        public void TakeHit(int damage)
        {
            TakeHit(damage, null);
        }

        public void TakeHit(int damage, Vector3? source)
        {
            if (!IsAlive || damage <= 0)
                return;

            if (dodge != null && dodge.IsInvulnerable)
            {
                ShowDefenseMessage("Golpe esquivado");
                return;
            }

            if (source.HasValue && guard != null && guard.TryBlockHitFrom(source.Value))
            {
                ShowDefenseMessage("Golpe bloqueado");
                return;
            }

            defenseMessageUntil = 0d;
            currentHealth = Mathf.Max(0, currentHealth - damage);
            stunnedUntil = Time.timeAsDouble + hitStunDuration;
            if (groundAttack != null)
                groundAttack.Interrupt();
            if (dodge != null)
                dodge.Interrupt();
            if (guard != null)
                guard.Stop();

            if (currentHealth > 0)
                return;

            if (motor != null)
                motor.enabled = false;
            if (groundAttack != null)
                groundAttack.enabled = false;
            if (dodge != null)
                dodge.enabled = false;
            if (guard != null)
                guard.enabled = false;
            if (targetLock != null)
                targetLock.enabled = false;
        }

        private void ShowDefenseMessage(string message)
        {
            defenseMessage = message;
            defenseMessageUntil = Time.timeAsDouble + 0.6f;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            GUI.Box(new Rect(16f, 16f, 108f, 30f), $"Vida  {currentHealth}/{maxHealth}");
            if (Time.timeAsDouble < defenseMessageUntil)
                GUI.Box(new Rect(16f, 50f, 140f, 26f), defenseMessage);
            else if (IsStunned)
                GUI.Box(new Rect(16f, 50f, 140f, 26f), "Aturdido");
            else if (guard != null && guard.IsGuarding)
                GUI.Box(new Rect(16f, 50f, 140f, 26f), guard.HasBlockWindow ? "Bloqueo" : "Guardia");
            if (currentHealth == 0)
            {
                GUI.Box(new Rect((Screen.width - 280f) * 0.5f, (Screen.height - 62f) * 0.5f, 280f, 62f),
                    "Derrota\nReiniciá el modo Play para volver a intentar.");
            }
        }
    }
}
