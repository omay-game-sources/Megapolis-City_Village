using System.Collections.Generic;
using UnityEngine;

namespace BeautifyEffect
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[ImageEffectAllowedInSceneView]
	public class Beautify : MonoBehaviour
	{
		[SerializeField]
		private BEAUTIFY_PRESET _preset;

		[SerializeField]
		private BEAUTIFY_QUALITY _quality;

		[SerializeField]
		private BeautifyProfile _profile;

		[SerializeField]
		private bool _compareMode;

		[SerializeField]
		private float _compareLineAngle;

		[SerializeField]
		private float _compareLineWidth;

		[SerializeField]
		private float _dither;

		[SerializeField]
		private float _ditherDepth;

		[SerializeField]
		private float _sharpenMinDepth;

		[SerializeField]
		private float _sharpenMaxDepth;

		[SerializeField]
		private float _sharpen;

		[SerializeField]
		private float _sharpenDepthThreshold;

		[SerializeField]
		private Color _tintColor;

		[SerializeField]
		private float _sharpenRelaxation;

		[SerializeField]
		private float _sharpenClamp;

		[SerializeField]
		private float _sharpenMotionSensibility;

		[SerializeField]
		private float _saturate;

		[SerializeField]
		private float _contrast;

		[SerializeField]
		private float _brightness;

		[SerializeField]
		private float _daltonize;

		[SerializeField]
		private bool _vignetting;

		[SerializeField]
		private Color _vignettingColor;

		[SerializeField]
		private bool _vignettingCircularShape;

		[SerializeField]
		private Texture2D _vignettingMask;

		[SerializeField]
		private bool _frame;

		[SerializeField]
		private Color _frameColor;

		[SerializeField]
		private Texture2D _frameMask;

		[SerializeField]
		private bool _sepia;

		[SerializeField]
		private float _sepiaIntensity;

		[SerializeField]
		private bool _nightVision;

		[SerializeField]
		private Color _nightVisionColor;

		[SerializeField]
		private bool _outline;

		[SerializeField]
		private Color _outlineColor;

		[SerializeField]
		private BEAUTIFY_OUTLINE_MODE _outlineMode;

		[SerializeField]
		private bool _thermalVision;

		[SerializeField]
		private bool _lensDirt;

		[SerializeField]
		private float _lensDirtThreshold;

		[SerializeField]
		private float _lensDirtIntensity;

		[SerializeField]
		private Texture2D _lensDirtTexture;

		[SerializeField]
		private bool _bloom;

		[SerializeField]
		private LayerMask _bloomCullingMask;

		[SerializeField]
		private float _bloomLayerMaskDownsampling;

		[SerializeField]
		private float _bloomIntensity;

		[SerializeField]
		private float _bloomMaxBrightness;

		[SerializeField]
		private float _bloomBoost0;

		[SerializeField]
		private float _bloomBoost1;

		[SerializeField]
		private float _bloomBoost2;

		[SerializeField]
		private float _bloomBoost3;

		[SerializeField]
		private float _bloomBoost4;

		[SerializeField]
		private float _bloomBoost5;

		[SerializeField]
		private bool _bloomAntiflicker;

		[SerializeField]
		private bool _bloomUltra;

		[SerializeField]
		private float _bloomThreshold;

		[SerializeField]
		private bool _bloomCustomize;

		[SerializeField]
		private bool _bloomDebug;

		[SerializeField]
		private float _bloomWeight0;

		[SerializeField]
		private float _bloomWeight1;

		[SerializeField]
		private float _bloomWeight2;

		[SerializeField]
		private float _bloomWeight3;

		[SerializeField]
		private float _bloomWeight4;

		[SerializeField]
		private float _bloomWeight5;

		[SerializeField]
		private bool _bloomBlur;

		[SerializeField]
		private float _bloomDepthAtten;

		[SerializeField]
		private float _bloomLayerZBias;

		[SerializeField]
		private bool _anamorphicFlares;

		[SerializeField]
		private float _anamorphicFlaresIntensity;

		[SerializeField]
		private bool _anamorphicFlaresAntiflicker;

		[SerializeField]
		private bool _anamorphicFlaresUltra;

		[SerializeField]
		private float _anamorphicFlaresThreshold;

		[SerializeField]
		private float _anamorphicFlaresSpread;

		[SerializeField]
		private bool _anamorphicFlaresVertical;

		[SerializeField]
		private Color _anamorphicFlaresTint;

		[SerializeField]
		private bool _depthOfField;

		[SerializeField]
		private bool _depthOfFieldTransparencySupport;

		[SerializeField]
		private Transform _depthOfFieldTargetFocus;

		[SerializeField]
		private bool _depthOfFieldDebug;

		[SerializeField]
		private bool _depthOfFieldAutofocus;

		[SerializeField]
		private LayerMask _depthOfFieldAutofocusLayerMask;

		[SerializeField]
		private LayerMask _depthOfFieldExclusionLayerMask;

		[SerializeField]
		private float _depthOfFieldExclusionLayerMaskDownsampling;

		[SerializeField]
		private float _depthOfFieldTransparencySupportDownsampling;

		[SerializeField]
		private float _depthOfFieldExclusionBias;

		[SerializeField]
		private float _depthOfFieldDistance;

		[SerializeField]
		private float _depthOfFieldFocusSpeed;

		[SerializeField]
		private int _depthOfFieldDownsampling;

		[SerializeField]
		private int _depthOfFieldMaxSamples;

		[SerializeField]
		private float _depthOfFieldFocalLength;

		[SerializeField]
		private float _depthOfFieldAperture;

		[SerializeField]
		private bool _depthOfFieldForegroundBlur;

		[SerializeField]
		private float _depthOfFieldForegroundDistance;

		[SerializeField]
		private bool _depthOfFieldBokeh;

		[SerializeField]
		private float _depthOfFieldBokehThreshold;

		[SerializeField]
		private float _depthOfFieldBokehIntensity;

		[SerializeField]
		private float _depthOfFieldMaxBrightness;

		[SerializeField]
		private FilterMode _depthOfFieldFilterMode;

		[SerializeField]
		private bool _eyeAdaptation;

		[SerializeField]
		private float _eyeAdaptationMinExposure;

		[SerializeField]
		private float _eyeAdaptationMaxExposure;

		[SerializeField]
		private float _eyeAdaptationSpeedToLight;

		[SerializeField]
		private float _eyeAdaptationSpeedToDark;

		[SerializeField]
		private bool _purkinje;

		[SerializeField]
		private float _purkinjeAmount;

		[SerializeField]
		private float _purkinjeLuminanceThreshold;

		[SerializeField]
		private BEAUTIFY_TMO _tonemap;

		[SerializeField]
		private bool _sunFlares;

		[SerializeField]
		private Transform _sun;

		[SerializeField]
		private float _sunFlaresIntensity;

		[SerializeField]
		private float _sunFlaresSolarWindSpeed;

		[SerializeField]
		private Color _sunFlaresTint;

		[SerializeField]
		private int _sunFlaresDownsampling;

		[SerializeField]
		private float _sunFlaresSunIntensity;

		[SerializeField]
		private float _sunFlaresSunDiskSize;

		[SerializeField]
		private float _sunFlaresSunRayDiffractionIntensity;

		[SerializeField]
		private float _sunFlaresSunRayDiffractionThreshold;

		[SerializeField]
		private float _sunFlaresCoronaRays1Length;

		[SerializeField]
		private int _sunFlaresCoronaRays1Streaks;

		[SerializeField]
		private float _sunFlaresCoronaRays1Spread;

		[SerializeField]
		private float _sunFlaresCoronaRays1AngleOffset;

		[SerializeField]
		private float _sunFlaresCoronaRays2Length;

		[SerializeField]
		private int _sunFlaresCoronaRays2Streaks;

		[SerializeField]
		private float _sunFlaresCoronaRays2Spread;

		[SerializeField]
		private float _sunFlaresCoronaRays2AngleOffset;

		[SerializeField]
		private float _sunFlaresGhosts1Size;

		[SerializeField]
		private float _sunFlaresGhosts1Offset;

		[SerializeField]
		private float _sunFlaresGhosts1Brightness;

		[SerializeField]
		private float _sunFlaresGhosts2Size;

		[SerializeField]
		private float _sunFlaresGhosts2Offset;

		[SerializeField]
		private float _sunFlaresGhosts2Brightness;

		[SerializeField]
		private float _sunFlaresGhosts3Size;

		[SerializeField]
		private float _sunFlaresGhosts3Brightness;

		[SerializeField]
		private float _sunFlaresGhosts3Offset;

		[SerializeField]
		private float _sunFlaresGhosts4Size;

		[SerializeField]
		private float _sunFlaresGhosts4Offset;

		[SerializeField]
		private float _sunFlaresGhosts4Brightness;

		[SerializeField]
		private float _sunFlaresHaloOffset;

		[SerializeField]
		private float _sunFlaresHaloAmplitude;

		[SerializeField]
		private float _sunFlaresHaloIntensity;

		[SerializeField]
		private bool _sunFlaresRotationDeadZone;

		[SerializeField]
		private bool _blur;

		[SerializeField]
		private float _blurIntensity;

		public bool isDirty;

		private static Beautify _beautify;

		public static string SKW_BLOOM;

		public static string SKW_SEPIA;

		public static string SKW_NIGHT_VISION;

		public static string SKW_THERMAL_VISION;

		public static string SKW_OUTLINE;

		public static string SKW_FRAME;

		public static string SKW_FRAME_MASK;

		public static string SKW_DALTONIZE;

		public static string SKW_DIRT;

		public static string SKW_VIGNETTING;

		public static string SKW_VIGNETTING_MASK;

		public static string SKW_DEPTH_OF_FIELD;

		public static string SKW_DEPTH_OF_FIELD_TRANSPARENT;

		public static string SKW_EYE_ADAPTATION;

		public static string SKW_TONEMAP_ACES;

		public static string SKW_PURKINJE;

		public static string SKW_BLOOM_USE_DEPTH;

		public static string SKW_BLOOM_USE_LAYER;

		private Material bMatDesktop;

		private Material bMatMobile;

		private Material bMatBasic;

		[SerializeField]
		private Material bMat;

		private Camera currentCamera;

		private Vector3 camPrevForward;

		private Vector3 camPrevPos;

		private float currSens;

		private int renderPass;

		private RenderTextureFormat rtFormat;

		private RenderTexture[] rt;

		private RenderTexture[] rtAF;

		private RenderTexture[] rtEA;

		private RenderTexture rtEAacum;

		private RenderTexture rtEAHist;

		private float dofPrevDistance;

		private float dofLastAutofocusDistance;

		private Vector4 dofLastBokehData;

		private Camera sceneCamera;

		private Camera depthCam;

		private GameObject depthCamObj;

		private List<string> shaderKeywords;

		private Shader depthShader;

		private Shader dofExclusionShader;

		private bool shouldUpdateMaterialProperties;

		private const string BEAUTIFY_BUILD_HINT = "BeautifyBuildHint54";

		private float sunFlareCurrentIntensity;

		private Vector4 sunLastScrPos;

		private float sunLastRot;

		private Texture2D flareNoise;

		private RenderTexture dofDepthTexture;

		private RenderTexture dofExclusionTexture;

		private RenderTexture bloomSourceTexture;

		private RenderTexture bloomSourceDepthTexture;

		private float sunFlareTime;

		private int dofCurrentLayerMaskValue;

		public BEAUTIFY_PRESET preset
		{
			get
			{
				return default(BEAUTIFY_PRESET);
			}
			set
			{
			}
		}

		public BEAUTIFY_QUALITY quality
		{
			get
			{
				return default(BEAUTIFY_QUALITY);
			}
			set
			{
			}
		}

		public BeautifyProfile profile
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool compareMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float compareLineAngle
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float compareLineWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float dither
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ditherDepth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpenMinDepth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpenMaxDepth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpen
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpenDepthThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color tintColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public float sharpenRelaxation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpenClamp
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sharpenMotionSensibility
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float saturate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float contrast
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float daltonize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool vignetting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color vignettingColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public bool vignettingCircularShape
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Texture2D vignettingMask
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool frame
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color frameColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Texture2D frameMask
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool sepia
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float sepiaIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool nightVision
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color nightVisionColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public bool outline
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color outlineColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public BEAUTIFY_OUTLINE_MODE outlineMode
		{
			get
			{
				return default(BEAUTIFY_OUTLINE_MODE);
			}
			set
			{
			}
		}

		public bool thermalVision
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool lensDirt
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float lensDirtThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float lensDirtIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Texture2D lensDirtTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool bloom
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public LayerMask bloomCullingMask
		{
			get
			{
				return default(LayerMask);
			}
			set
			{
			}
		}

		public float bloomLayerMaskDownsampling
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomMaxBrightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost0
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost1
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost2
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost3
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost4
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomBoost5
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool bloomAntiflicker
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool bloomUltra
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float bloomThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool bloomCustomize
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool bloomDebug
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float bloomWeight0
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomWeight1
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomWeight2
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomWeight3
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomWeight4
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomWeight5
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool bloomBlur
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float bloomDepthAtten
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float bloomLayerZBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool anamorphicFlares
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float anamorphicFlaresIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool anamorphicFlaresAntiflicker
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool anamorphicFlaresUltra
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float anamorphicFlaresThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float anamorphicFlaresSpread
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool anamorphicFlaresVertical
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Color anamorphicFlaresTint
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public bool depthOfField
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool depthOfFieldTransparencySupport
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Transform depthOfFieldTargetFocus
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool depthOfFieldDebug
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool depthOfFieldAutofocus
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public LayerMask depthOfFieldAutofocusLayerMask
		{
			get
			{
				return default(LayerMask);
			}
			set
			{
			}
		}

		public LayerMask depthOfFieldExclusionLayerMask
		{
			get
			{
				return default(LayerMask);
			}
			set
			{
			}
		}

		public float depthOfFieldExclusionLayerMaskDownsampling
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldTransparencySupportDownsampling
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldExclusionBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldFocusSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int depthOfFieldDownsampling
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int depthOfFieldMaxSamples
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float depthOfFieldFocalLength
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldAperture
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool depthOfFieldForegroundBlur
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float depthOfFieldForegroundDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool depthOfFieldBokeh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float depthOfFieldBokehThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldBokehIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float depthOfFieldMaxBrightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public FilterMode depthOfFieldFilterMode
		{
			get
			{
				return default(FilterMode);
			}
			set
			{
			}
		}

		public bool eyeAdaptation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float eyeAdaptationMinExposure
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float eyeAdaptationMaxExposure
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float eyeAdaptationSpeedToLight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float eyeAdaptationSpeedToDark
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool purkinje
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float purkinjeAmount
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float purkinjeLuminanceThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public BEAUTIFY_TMO tonemap
		{
			get
			{
				return default(BEAUTIFY_TMO);
			}
			set
			{
			}
		}

		public bool sunFlares
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Transform sun
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float sunFlaresIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresSolarWindSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color sunFlaresTint
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public int sunFlaresDownsampling
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float sunFlaresSunIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresSunDiskSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresSunRayDiffractionIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresSunRayDiffractionThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays1Length
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int sunFlaresCoronaRays1Streaks
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays1Spread
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays1AngleOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays2Length
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int sunFlaresCoronaRays2Streaks
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays2Spread
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresCoronaRays2AngleOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts1Size
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts1Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts1Brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts2Size
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts2Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts2Brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts3Size
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts3Brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts3Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts4Size
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts4Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresGhosts4Brightness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresHaloOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresHaloAmplitude
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float sunFlaresHaloIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool sunFlaresRotationDeadZone
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool blur
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float blurIntensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static Beautify instance => null;

		public Camera cameraEffect => null;

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void Reset()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnPreCull()
		{
		}

		private void CleanUpRT()
		{
		}

		private void CheckDoFTransparencySupport()
		{
		}

		private void CheckDoFExclusionMask()
		{
		}

		private void CheckBloomCullingLayer()
		{
		}

		protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}

		private void BlurThis(RenderTexture rt)
		{
		}

		private void BlurThisDownscaling(RenderTexture rt, RenderTexture downscaled)
		{
		}

		private RenderTexture BlurThisOneDirection(RenderTexture rt, bool vertical)
		{
			return null;
		}

		private void BlurThisDoF(RenderTexture rt, int renderPass)
		{
		}

		private void OnDidApplyAnimationProperties()
		{
		}

		public void UpdateQualitySettings()
		{
		}

		public void UpdateMaterialProperties()
		{
		}

		private void UpdateMaterialPropertiesNow()
		{
		}

		private void UpdateMaterialBloomIntensityAndThreshold()
		{
		}

		private void UpdateMaterialAnamorphicIntensityAndThreshold()
		{
		}

		private void UpdateSharpenParams(float sharpen)
		{
		}

		private void UpdateDepthOfFieldData()
		{
		}

		private void UpdateDepthOfFieldBlurData(Vector2 blurDir)
		{
		}

		private void UpdateDoFAutofocusDistance()
		{
		}
	}
}
