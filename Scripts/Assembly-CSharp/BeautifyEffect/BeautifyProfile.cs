using UnityEngine;

namespace BeautifyEffect
{
	[CreateAssetMenu]
	public class BeautifyProfile : ScriptableObject
	{
		public float dither;

		public float ditherDepth;

		public float sharpenMinDepth;

		public float sharpenMaxDepth;

		public float sharpen;

		public float sharpenDepthThreshold;

		public Color tintColor;

		public float sharpenRelaxation;

		public float sharpenClamp;

		public float sharpenMotionSensibility;

		public float saturate;

		public float contrast;

		public float brightness;

		public float daltonize;

		public bool vignetting;

		public Color vignettingColor;

		public bool vignettingCircularShape;

		public Texture2D vignettingMask;

		public bool frame;

		public Color frameColor;

		public Texture2D frameMask;

		public bool sepia;

		public float sepiaIntensity;

		public bool nightVision;

		public Color nightVisionColor;

		public bool outline;

		public Color outlineColor;

		public BEAUTIFY_OUTLINE_MODE outlineMode;

		public bool thermalVision;

		public bool lensDirt;

		public float lensDirtThreshold;

		public float lensDirtIntensity;

		public Texture2D lensDirtTexture;

		public bool bloom;

		public LayerMask bloomCullingMask;

		public float bloomLayerMaskDownsampling;

		public float bloomIntensity;

		public float bloomMaxBrightness;

		public float bloomBoost0;

		public float bloomBoost1;

		public float bloomBoost2;

		public float bloomBoost3;

		public float bloomBoost4;

		public float bloomBoost5;

		public bool bloomAntiflicker;

		public bool bloomUltra;

		public float bloomThreshold;

		public bool bloomCustomize;

		public float bloomWeight0;

		public float bloomWeight1;

		public float bloomWeight2;

		public float bloomWeight3;

		public float bloomWeight4;

		public float bloomWeight5;

		public bool bloomBlur;

		public float bloomDepthAtten;

		public float bloomLayerZBias;

		public bool anamorphicFlares;

		public float anamorphicFlaresIntensity;

		public bool anamorphicFlaresAntiflicker;

		public bool anamorphicFlaresUltra;

		public float anamorphicFlaresThreshold;

		public float anamorphicFlaresSpread;

		public bool anamorphicFlaresVertical;

		public Color anamorphicFlaresTint;

		public bool depthOfField;

		public bool depthOfFieldTransparencySupport;

		public Transform depthOfFieldTargetFocus;

		public bool depthOfFieldAutofocus;

		public LayerMask depthOfFieldAutofocusLayerMask;

		public LayerMask depthOfFieldExclusionLayerMask;

		public float depthOfFieldExclusionLayerMaskDownsampling;

		public float depthOfFieldTransparencySupportDownsampling;

		public float depthOfFieldExclusionBias;

		public float depthOfFieldDistance;

		public float depthOfFieldFocusSpeed;

		public int depthOfFieldDownsampling;

		public int depthOfFieldMaxSamples;

		public float depthOfFieldFocalLength;

		public float depthOfFieldAperture;

		public bool depthOfFieldForegroundBlur;

		public float depthOfFieldForegroundDistance;

		public bool depthOfFieldBokeh;

		public float depthOfFieldBokehThreshold;

		public float depthOfFieldBokehIntensity;

		public float depthOfFieldMaxBrightness;

		public FilterMode depthOfFieldFilterMode;

		public bool eyeAdaptation;

		public float eyeAdaptationMinExposure;

		public float eyeAdaptationMaxExposure;

		public float eyeAdaptationSpeedToLight;

		public float eyeAdaptationSpeedToDark;

		public bool purkinje;

		public float purkinjeAmount;

		public float purkinjeLuminanceThreshold;

		public BEAUTIFY_TMO tonemap;

		public bool sunFlares;

		public float sunFlaresIntensity;

		public float sunFlaresSolarWindSpeed;

		public Color sunFlaresTint;

		public int sunFlaresDownsampling;

		public float sunFlaresSunIntensity;

		public float sunFlaresSunDiskSize;

		public float sunFlaresSunRayDiffractionIntensity;

		public float sunFlaresSunRayDiffractionThreshold;

		public float sunFlaresCoronaRays1Length;

		public int sunFlaresCoronaRays1Streaks;

		public float sunFlaresCoronaRays1Spread;

		public float sunFlaresCoronaRays1AngleOffset;

		public float sunFlaresCoronaRays2Length;

		public int sunFlaresCoronaRays2Streaks;

		public float sunFlaresCoronaRays2Spread;

		public float sunFlaresCoronaRays2AngleOffset;

		public float sunFlaresGhosts1Size;

		public float sunFlaresGhosts1Offset;

		public float sunFlaresGhosts1Brightness;

		public float sunFlaresGhosts2Size;

		public float sunFlaresGhosts2Offset;

		public float sunFlaresGhosts2Brightness;

		public float sunFlaresGhosts3Size;

		public float sunFlaresGhosts3Brightness;

		public float sunFlaresGhosts3Offset;

		public float sunFlaresGhosts4Size;

		public float sunFlaresGhosts4Offset;

		public float sunFlaresGhosts4Brightness;

		public float sunFlaresHaloOffset;

		public float sunFlaresHaloAmplitude;

		public float sunFlaresHaloIntensity;

		public bool sunFlaresRotationDeadZone;

		public bool blur;

		public float blurIntensity;

		public void Load(Beautify b)
		{
		}

		public void Save(Beautify b)
		{
		}
	}
}
