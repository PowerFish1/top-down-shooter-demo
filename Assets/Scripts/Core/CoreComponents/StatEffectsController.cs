using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


namespace Powerfish.CoreSystem.CoreComponents
{
    public class StatEffectsController : CoreComponent
    {
        [SerializeField] private Volume globalVolume;
        private Stats stats;

        private ChromaticAberration chromaticAberration;
        private ColorAdjustments colorAdjustments;
        private Vignette vignette;

        public float ChromaticAberationIntensityMaxValueHealthThreshold = 0.6f;
        public float ColorAdjustmentsSaturationMaxValueChange = -40f;
        public float ColorAdjustmentsRGBMaxValueChangeRate = 0.25f;
        public float VignetteIntensityConstantValueMaxThreshold = 0.15f;
        public float VignetteIntensityConstantMaxValueHealthThreshold = 0.8f;
        public float VignettePulseRateMaxValue = 0.04f;
        public float VignettePulseRateMinValue = 0.02f;
        public float VignettePulseRateMaxValueMinHealthThreshold = 0.2f;
        public float VignetteIntensityMaxValue = 0.25f;
        public float VignettePulseMinSpeed = 0.02f;
        public float VignettePulseMaxSpeed = 0.07f;

        protected override void Awake()
        {
            base.Awake();
            stats = Core.GetCoreComponent<Stats>();
        }

        private void Start()
        {
            if (globalVolume?.profile?.TryGet<ChromaticAberration>(out var chromAb) == true)
            {
                chromaticAberration = chromAb;
            }
            if (globalVolume?.profile?.TryGet<ColorAdjustments>(out var colorAdj) == true)
            {
                colorAdjustments = colorAdj;
            }
            if (globalVolume?.profile?.TryGet<Vignette>(out var vign) == true)
            {
                vignette = vign;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Subscribe to events only if the stats exist
            var healthStat = stats?.GetStat(StatType.Health);
            if (healthStat != null)
            {
                healthStat.OnCurrentValueChanged += ChromaticAberrationEffects;
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // Unsubscribe from events
            var healthStat = stats?.GetStat(StatType.Health);
            if (healthStat != null)
            {
                healthStat.OnCurrentValueChanged -= ChromaticAberrationEffects;
            }
        }

        private void Update()
        {
            VignetteEffects();
        }

        private void VignetteEffects()
        {
            if (vignette != null && stats.HasStat(StatType.Health))
            {
                var healthStat = stats.GetStat(StatType.Health);
                float healthPercentage = healthStat.CurrentValue / healthStat.MaxValue;

                if (healthPercentage >= VignetteIntensityConstantMaxValueHealthThreshold)
                {
                    float targetIntensity = Mathf.SmoothStep(0f, VignetteIntensityConstantValueMaxThreshold, (1 - healthPercentage) / (1 - VignetteIntensityConstantMaxValueHealthThreshold));
                    vignette.intensity.value = targetIntensity;
                }
                else if (healthPercentage >= VignettePulseRateMaxValueMinHealthThreshold || healthPercentage > 0)
                {
                    float pulseRate = Mathf.Lerp(VignettePulseRateMinValue, VignettePulseRateMaxValue, (VignetteIntensityConstantMaxValueHealthThreshold - healthPercentage) / (VignetteIntensityConstantMaxValueHealthThreshold - VignettePulseRateMaxValueMinHealthThreshold));
                    float intensityLinear = Mathf.Lerp(VignetteIntensityConstantValueMaxThreshold, VignetteIntensityMaxValue, (VignetteIntensityConstantMaxValueHealthThreshold - healthPercentage) / (VignetteIntensityConstantMaxValueHealthThreshold - VignettePulseRateMaxValueMinHealthThreshold));
                    float pulseSpeed = Mathf.Lerp(VignettePulseMinSpeed, VignettePulseMaxSpeed, (VignetteIntensityConstantMaxValueHealthThreshold - healthPercentage) / (VignetteIntensityConstantMaxValueHealthThreshold - VignettePulseRateMaxValueMinHealthThreshold));

                    float targetIntensity = intensityLinear + Mathf.PingPong(Time.time * pulseSpeed, pulseRate);
                    vignette.intensity.value = targetIntensity;
                }
                else if (healthPercentage == 0)
                {
                    vignette.intensity.value = VignetteIntensityMaxValue + VignettePulseRateMaxValue;
                }
            }
        }

        private void ChromaticAberrationEffects()
        {
            if (chromaticAberration != null && stats.HasStat(StatType.Health))
            {
                var healthStat = stats.GetStat(StatType.Health);
                float healthPercentage = healthStat.CurrentValue / healthStat.MaxValue;
                chromaticAberration.intensity.value = (1 - healthPercentage) * (1 / ChromaticAberationIntensityMaxValueHealthThreshold);
            }
        }
    }
}
