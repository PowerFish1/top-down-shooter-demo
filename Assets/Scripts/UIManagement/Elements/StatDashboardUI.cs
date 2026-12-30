using Powerfish.CoreSystem.CoreComponents;
using Powerfish.CoreSystem.StatSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Powerfish.UIManagement.Elements
{
    // Entity-specific stat bar with world position tracking
    public class StatDashboardUI : MonoBehaviour
    {
        [SerializeField] private Image armorBarImage;
        [SerializeField] private Image healthBarImage;
        [SerializeField] private Image glowImage;
        private Stats stats;
        private UnityEngine.Transform entityTransform;
        private Camera _mainCamera;

        private Camera MainCamera
        {
            get
            {
                if (_mainCamera == null)
                {
                    _mainCamera = FindAnyObjectByType<Camera>();
                }
                return _mainCamera;
            }
            set
            {
                _mainCamera = value;
            }
        }

        public void Initialize(GameObject entity, Stats entityStats)
        {
            stats = entityStats;
            entityTransform = entity.transform;
            MainCamera = Camera.main;

            if (stats != null)
            {
                stats.Armor.OnCurrentValueChanged += UpdateArmorBar;
                stats.Health.OnCurrentValueChanged += UpdateHealthBar;

                // Initial update
                UpdateArmorBar();
                UpdateHealthBar();
            }
        }

        private void Update()
        {
            if (entityTransform != null && MainCamera != null)
            {
                Vector3 worldPosition = entityTransform.position;
                transform.position = worldPosition;
            }
        }

        private void UpdateHealthBar()
        {
            if (stats?.Health != null && healthBarImage != null)
            {
                float percentage = GetStatPercentage(stats.Health);
                healthBarImage.fillAmount = percentage;
            }
        }

        private void UpdateArmorBar()
        {
            if (stats?.Armor != null && armorBarImage != null)
            {
                float percentage = GetStatPercentage(stats.Armor);
                armorBarImage.fillAmount = percentage;
            }
        }

        private float GetStatPercentage(Stat stat)
        {
            if (stat == null) return 0f;

            // If the stat has a cap, use MaxValue
            if (stat.HasCap && stat.MaxValue > 0)
            {
                return Mathf.Clamp01(stat.CurrentValue / stat.MaxValue);
            }

            // If no cap, we need a different approach
            // For health/armor without caps, you might want to use InitialValue as reference
            if (stat.InitialValue > 0)
            {
                return Mathf.Clamp01(stat.CurrentValue / stat.InitialValue);
            }

            // Fallback: if current value is positive, show as full
            return stat.CurrentValue > 0 ? 1f : 0f;
        }

        public void EnableGlow(bool enable)
        {
            if (glowImage != null)
            {
                glowImage.enabled = enable;
            }
        }

        private void OnDestroy()
        {
            if (stats != null)
            {
                if (stats.Health != null)
                    stats.Health.OnCurrentValueChanged -= UpdateHealthBar;

                if (stats.Armor != null)
                    stats.Armor.OnCurrentValueChanged -= UpdateArmorBar;
            }
        }
    }
}