using System.Collections.Generic;
using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    public sealed class PracticeTarget : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly List<PracticeTarget> activeTargets = new List<PracticeTarget>();

        [SerializeField, Min(1)] private int maxHealth = 3;
        [SerializeField, Min(0f)] private float aimHeight = 1.1f;
        [SerializeField, Min(0.01f)] private float flashDuration = 0.12f;
        [SerializeField] private Color idleColor = new Color(0.12f, 0.52f, 0.8f);
        [SerializeField] private Color hitColor = new Color(1f, 0.55f, 0.05f);

        [Tooltip("Runtime health. Initialized from Max Health when entering Play.")]
        [SerializeField] private int currentHealth = 3;

        private Renderer[] renderers;
        private MaterialPropertyBlock properties;
        private double flashUntil;
        private bool flashing;

        internal event System.Action Interrupted;

        internal static IReadOnlyList<PracticeTarget> ActiveTargets => activeTargets;
        public bool IsAlive => isActiveAndEnabled && currentHealth > 0;
        public Vector3 AimPoint => transform.position + Vector3.up * aimHeight;
        public int MaxHealth
        {
            get => maxHealth;
            set => maxHealth = Mathf.Max(1, value);
        }

        public Color IdleColor
        {
            get => idleColor;
            set => idleColor = value;
        }

        private void Awake()
        {
            currentHealth = maxHealth;
            renderers = GetComponentsInChildren<Renderer>();
            properties = new MaterialPropertyBlock();
            SetColor(idleColor);
        }

        private void OnEnable()
        {
            activeTargets.Add(this);
        }

        private void OnDisable()
        {
            activeTargets.Remove(this);
        }

        private void Update()
        {
            if (!flashing || Time.timeAsDouble < flashUntil)
                return;

            flashing = false;
            if (currentHealth == 0)
                gameObject.SetActive(false);
            else
                SetColor(idleColor);
        }

        public void TakeHit(int damage)
        {
            TryTakeHit(damage, interrupts: false);
        }

        internal bool TryTakeHit(int damage, bool interrupts)
        {
            if (!isActiveAndEnabled || currentHealth <= 0 || damage <= 0)
                return false;

            currentHealth = Mathf.Max(0, currentHealth - damage);
            flashUntil = Time.timeAsDouble + flashDuration;
            flashing = true;
            SetColor(hitColor);

            // Keep the last flash visible after the target stops taking hits and blocking movement.
            if (currentHealth == 0)
            {
                foreach (Collider hitbox in GetComponentsInChildren<Collider>())
                    hitbox.enabled = false;
            }
            else if (interrupts)
            {
                Interrupted?.Invoke();
            }

            return true;
        }

        private void SetColor(Color color)
        {
            foreach (Renderer targetRenderer in renderers)
            {
                targetRenderer.GetPropertyBlock(properties);
                properties.SetColor(BaseColor, color);
                targetRenderer.SetPropertyBlock(properties);
            }
        }
    }
}
