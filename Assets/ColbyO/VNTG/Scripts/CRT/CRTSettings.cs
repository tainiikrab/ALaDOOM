using UnityEngine;
using UnityEngine.Rendering;

//-----------------------------------------------------------------------
// Author:  Colby-O
// File:    CRTSettings.cs
//-----------------------------------------------------------------------
namespace ColbyO.VNTG.CRT
{
    [System.Serializable, VolumeComponentMenu("VNTG/CRT Settings")]
    public class CRTSettings : VolumeComponent, IPostProcessComponent
    {
        // Settings
        public BoolParameter Enabled = new BoolParameter(true, overrideState: true);
        public BoolParameter ShowInSceneView = new BoolParameter(false, overrideState: true);

        // Screen
        public BoolParameter EnableScreenSettings = new BoolParameter(false, overrideState: true);
        public Vector2Parameter ScreenResolution = new Vector2Parameter(new Vector2(640f, 480f), overrideState: true);
        public BoolParameter UseMaxFPS = new BoolParameter(false, overrideState: true);
        public ClampedIntParameter RefreshRate = new ClampedIntParameter(50, 0, 360, overrideState: true);
        public ClampedFloatParameter DecayRate = new ClampedFloatParameter(0.9f, 0f, 1f, overrideState: true);
        public BoolParameter EnableInterlacedRendering = new BoolParameter(true, overrideState: true);

        // Screen Shape
        public BoolParameter EnableScreenBend = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter ScreenBend = new ClampedFloatParameter(4f, 0f, 100f, overrideState: true);

        // Vignette
        public BoolParameter EnableVignette = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter ScreenRoundness = new ClampedFloatParameter(1f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter VignetteOpacity = new ClampedFloatParameter(1f, 0f, 1f, overrideState: true);

        // Scanlines
        public BoolParameter EnableScanlines = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter ScanLineVerticalOpacity = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter ScanLineHorizontalOpacity = new ClampedFloatParameter(1f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter ScanLineVerticalSpeed = new ClampedFloatParameter(0.1f, -1f, 1f, overrideState: true);
        public ClampedFloatParameter ScanLineHorizontalSpeed = new ClampedFloatParameter(-0.2f, -1f, 1f, overrideState: true);
        public ClampedFloatParameter ScanLineStrength = new ClampedFloatParameter(0.2f, 0f, 1f, overrideState: true);

        // Noise
        public BoolParameter EnableNoise = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter NoiseScale = new ClampedFloatParameter(0.9f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter NoiseRBGOffsetX = new ClampedFloatParameter(0.4f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter NoiseRBGOffsetY = new ClampedFloatParameter(0.7f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter NoiseSpeed = new ClampedFloatParameter(0.1f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter NoiseFade = new ClampedFloatParameter(0.55f, 0f, 1f, overrideState: true);

        // VHS
        public BoolParameter EnableVhs = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter VhsSmear = new ClampedFloatParameter(0.95f, 0.01f, 1f, overrideState: true);

        // Tracking
        public BoolParameter EnableTrackerLine = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter TrackingSpeed = new ClampedFloatParameter(4f, 1f, 20f, overrideState: true);
        public ClampedFloatParameter TrackingJitter = new ClampedFloatParameter(4f, 0f, 50f, overrideState: true);

        // Glitch
        public BoolParameter EnableGlitch = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter GlitchChance = new ClampedFloatParameter(0.2f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter GlitchLength = new ClampedFloatParameter(15f, 0f, 30f, overrideState: true);

        // Signal Interference
        public BoolParameter EnableSignalInterference = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter InterferenceFrequency = new ClampedFloatParameter(70f, 0f, 200f, overrideState: true);
        public ClampedFloatParameter InterferenceAmplitude = new ClampedFloatParameter(0.25f, 0f, 1f, overrideState: true);

        // Chromatic Aberration
        public BoolParameter EnableChromaticAberration = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter ChromaticOffset = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter ChromaticOffsetSpeed = new ClampedFloatParameter(0.1f, 0f, 1f, overrideState: true);

        // Subpixels
        public BoolParameter EnableSubPixels = new BoolParameter(false, overrideState: true);
        public EnumParameter<CRTSubPixelMode> SubPixelMode = new EnumParameter<CRTSubPixelMode>(CRTSubPixelMode.None, overrideState: true);
        public ClampedFloatParameter SubPixelDensity = new ClampedFloatParameter(100f, 100f, 400f, overrideState: true);

        // Unsharp
        public BoolParameter EnableUnsharp = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter UnsharpAmount = new ClampedFloatParameter(1.5f, 0f, 5f, overrideState: true);
        public ClampedFloatParameter UnsharpRadius = new ClampedFloatParameter(1f, 0f, 5f, overrideState: true);
        public ClampedFloatParameter UnsharpThreshold = new ClampedFloatParameter(0.02f, 0f, 0.5f, overrideState: true);

        // Color Clamp
        public BoolParameter EnableClampColor = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter ClampBlack = new ClampedFloatParameter(0.05f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter ClampWhite = new ClampedFloatParameter(0.95f, 0f, 1f, overrideState: true);
        public ColorParameter ShadowTint = new ColorParameter(new Color(0.7f, 0.6f, 0.9f), overrideState: true);

        // Color Adjustment
        public BoolParameter EnableColorAdjustment = new BoolParameter(false, overrideState: true);
        public ClampedFloatParameter Gamma = new ClampedFloatParameter(0.374f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter Brightness = new ClampedFloatParameter(0.5f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter Contrast = new ClampedFloatParameter(0.5f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter Saturation = new ClampedFloatParameter(0.5f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter Hue = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter RedShift = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter BlueShift = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public ClampedFloatParameter GreenShift = new ClampedFloatParameter(0f, 0f, 1f, overrideState: true);
        public BoolParameter IsMonochrome = new BoolParameter(false, overrideState: true);

        public bool IsActive() => Enabled.value && AnyEffectEnabled();

        public bool IsTileCompatible() => false;

        public bool AnyEffectEnabled()
        {
            return EnableScreenSettings.value
                || EnableScreenBend.value
                || EnableVignette.value
                || EnableScanlines.value
                || EnableNoise.value
                || EnableVhs.value
                || EnableTrackerLine.value
                || EnableGlitch.value
                || EnableSignalInterference.value
                || EnableChromaticAberration.value
                || EnableSubPixels.value
                || EnableUnsharp.value
                || EnableClampColor.value
                || EnableColorAdjustment.value;
        }
    }
}
