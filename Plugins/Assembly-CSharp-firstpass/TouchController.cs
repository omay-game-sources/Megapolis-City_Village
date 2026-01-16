using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class TouchController : MonoBehaviour
{
	public enum RealWorldUnit
	{
		CM = 0,
		INCH = 1
	}

	public enum PreviewMode
	{
		RELEASED = 0,
		PRESSED = 1,
		DISABLED = 2
	}

	public enum LayoutAnchor
	{
		BOTTOM_LEFT = 0,
		BOTTOM_CENTER = 1,
		BOTTOM_RIGHT = 2,
		MID_LEFT = 3,
		MID_CENTER = 4,
		MID_RIGHT = 5,
		TOP_LEFT = 6,
		TOP_CENTER = 7,
		TOP_RIGHT = 8
	}

	public enum ControlShape
	{
		CIRCLE = 0,
		RECT = 1,
		SCREEN_REGION = 2
	}

	public enum ScreenEmuMode
	{
		PIXEL_PERFECT = 0,
		PHYSICAL = 1,
		EXPAND = 2
	}

	public enum EventResult
	{
		NOT_HANDLED = 0,
		HANDLED = 1,
		SHARED = 2
	}

	public struct HitTestResult
	{
		public bool hit;

		public float dist;

		public int prio;

		public bool hitInside;

		public float distScale;

		public HitTestResult(bool hit)
		{
			this.hit = false;
			dist = 0f;
			prio = 0;
			hitInside = false;
			distScale = 0f;
		}

		public bool IsCloserThan(HitTestResult r)
		{
			return false;
		}
	}

	[Serializable]
	public class LayoutBox
	{
		public string name;

		public LayoutAnchor anchor;

		public bool allowNonuniformScale;

		public bool ignoreLeftHandedMode;

		public bool alwaysFill;

		public Rect normalizedRect;

		public float horzMarginMax;

		public float vertMarginMax;

		public bool uniformMargins;

		private TouchController joy;

		private Vector2 contentOfs;

		private Vector2 contentSize;

		private Vector2 contentPosScale;

		private float contentSizeScale;

		private Vector2 screenDstOfs;

		private Rect contentScreenBox;

		private Rect availableScreenBox;

		public Color debugColor;

		public bool debugDraw;

		public LayoutBox(string name, float left, float top, float width, float height, LayoutAnchor anchor)
		{
		}

		public void SetController(TouchController joy)
		{
		}

		public void ResetContent()
		{
		}

		private void AddContentMinMax(Vector2 bbmin, Vector2 bbmax)
		{
		}

		public void AddContent(Vector2 cen, float size)
		{
		}

		public void AddContent(Vector2 cen, Vector2 size)
		{
		}

		public void ContentFinalize()
		{
		}

		public Vector2 GetScreenPos(Vector2 pos)
		{
			return default(Vector2);
		}

		public float GetScreenSize(float size)
		{
			return 0f;
		}

		public Vector2 GetScreenSize(Vector2 size)
		{
			return default(Vector2);
		}
	}

	public struct AnimFloat
	{
		public float start;

		public float end;

		public float cur;

		public void Reset(float val)
		{
		}

		public void MoveTo(float val)
		{
		}

		public void Update(float lerpt)
		{
		}
	}

	public struct AnimColor
	{
		public Color start;

		public Color end;

		public Color cur;

		public void Reset(Color val)
		{
		}

		public void MoveTo(Color val)
		{
		}

		public void Update(float lerpt)
		{
		}
	}

	public bool automaticMode;

	public bool manualGui;

	public bool autoActivate;

	public bool disableWhenNoTouchScreen;

	public int guiDepth;

	public int guiPressedOfs;

	public float fingerBufferCm;

	private float fingerBufferRadPx;

	public float stickMagnetAngleMargin;

	public float stickDigitalEnterThresh;

	public float stickDigitalLeaveThresh;

	public float touchTapMaxTime;

	public float doubleTapMaxGapTime;

	public float strictMultiFingerMaxTime;

	public float velPreserveTime;

	public float touchTapMaxDistCm;

	public float twistThresh;

	public float pinchMinDistCm;

	public float twistSafeFingerDistCm;

	public float curTime;

	public float deltaTime;

	public float invDeltaTime;

	private float lastRealTime;

	private bool initialized;

	public TouchStick[] sticks;

	public TouchZone[] touchZones;

	public LayoutBox[] layoutBoxes;

	[NonSerialized]
	private TouchStick blankStick;

	[NonSerialized]
	private TouchZone blankZone;

	[NonSerialized]
	private List<TouchableControl> touchables;

	[NonSerialized]
	private List<Rect> maskAreas;

	private bool layoutDirtyFlag;

	private bool contentDirtyFlag;

	private bool releaseTouchesFlag;

	public float pressAnimDuration;

	public float releaseAnimDuration;

	public float disableAnimDuration;

	public float enableAnimDuration;

	public float cancelAnimDuration;

	public float showAnimDuration;

	public float hideAnimDuration;

	public float releasedZoneScale;

	public float pressedZoneScale;

	public float disabledZoneScale;

	public float releasedStickHatScale;

	public float pressedStickHatScale;

	public float disabledStickHatScale;

	public float releasedStickBaseScale;

	public float pressedStickBaseScale;

	public float disabledStickBaseScale;

	public Color defaultPressedZoneColor;

	public Color defaultReleasedZoneColor;

	public Color defaultDisabledZoneColor;

	public Color defaultPressedStickHatColor;

	public Color defaultReleasedStickHatColor;

	public Color defaultDisabledStickHatColor;

	public Color defaultPressedStickBaseColor;

	public Color defaultReleasedStickBaseColor;

	public Color defaultDisabledStickBaseColor;

	private float globalAlpha;

	private float globalAlphaStart;

	private float globalAlphaEnd;

	private AnimTimer globalAlphaTimer;

	private int screenWidth;

	private int screenHeight;

	private bool disableAll;

	private bool leftHandedMode;

	public const int DEFAULT_ZONE_PRIO = 0;

	public const int DEFAULT_STICK_PRIO = 0;

	private const int MAX_EVENT_SHARE_COUNT = 8;

	private const float NON_MOBILE_DIAGONAL_INCHES = 7f;

	private const float DEFAULT_MONITOR_DPI = 96f;

	public KeyCode debugSecondTouchDragModeKey;

	public KeyCode debugSecondTouchPinchModeKey;

	public KeyCode debugSecondTouchTwistModeKey;

	public bool debugDrawTouches;

	public bool debugDrawLayoutBoxes;

	public bool debugDrawAreas;

	public Texture2D debugTouchSprite;

	public Texture2D debugSecondTouchSprite;

	public Color debugFirstTouchNormalColor;

	public Color debugFirstTouchActiveColor;

	public Color debugSecondTouchNormalColor;

	public Color debugSecondTouchActiveColor;

	public Texture2D defaultZoneImg;

	public Texture2D defaultStickHatImg;

	public Texture2D defaultStickBaseImg;

	public Texture2D debugCircleImg;

	public Texture2D debugRectImg;

	public bool screenEmuOn;

	public bool screenEmuPortrait;

	public bool screenEmuShrink;

	public Vector2 screenEmuPan;

	public int screenEmuHwDpi;

	public ScreenEmuMode screenEmuMode;

	public int screenEmuHwHorzRes;

	public int screenEmuHwVertRes;

	public float monitorDiagonal;

	public Color screenEmuBorderColor;

	public Color screenEmuBorderBadColor;

	public RealWorldUnit rwUnit;

	public PreviewMode previewMode;

	private bool customLayoutNeedsRebuild;

	private Vector2 emuMousePos;

	public int version;

	public const int LayoutBoxCount = 16;

	public float twistSafeFingerDistPx;

	public float pinchMinDistPx;

	public float touchTapMaxDistPx;

	private static float wp8dpi;

	private static int wp8width;

	private static int wp8height;

	[NonSerialized]
	private double editorLastSafetyUpdateTime;

	[NonSerialized]
	private const double EDITOR_SAFETY_UPDATE_INTERVAL = 2.0;

	public int StickCount => 0;

	public int ZoneCount => 0;

	public int ControlCount => 0;

	public void InitController()
	{
	}

	public void PollController()
	{
	}

	public void UpdateController()
	{
	}

	public void DrawControllerGUI()
	{
	}

	public void ResetController()
	{
	}

	public void ReleaseTouches()
	{
	}

	public void ShowController(float animDuration)
	{
	}

	public void HideController(float animDuration)
	{
	}

	public float GetAlpha()
	{
		return 0f;
	}

	public void DisableController()
	{
	}

	public void EnableController()
	{
	}

	public bool ControllerEnabled()
	{
		return false;
	}

	public bool LayoutChanged()
	{
		return false;
	}

	public void LayoutChangeHandled()
	{
	}

	public void ResetAllRects()
	{
	}

	public float GetDPI()
	{
		return 0f;
	}

	public float GetDPCM()
	{
		return 0f;
	}

	public float GetActualDPI()
	{
		return 0f;
	}

	public Rect GetScreenEmuRect()
	{
		return default(Rect);
	}

	public Rect GetScreenEmuRect(bool viewportRect)
	{
		return default(Rect);
	}

	public bool GetLeftHandedMode()
	{
		return false;
	}

	public void SetLeftHandedMode(bool enableLeftedHandMode)
	{
	}

	public void ResetMaskAreas()
	{
	}

	public void AddMaskArea(Rect r)
	{
	}

	public int GetStickCount()
	{
		return 0;
	}

	public int GetStickId(string name)
	{
		return 0;
	}

	public TouchStick GetStick(int id)
	{
		return null;
	}

	public TouchStick GetStick(string name)
	{
		return null;
	}

	public TouchStick GetStickOrNull(int id)
	{
		return null;
	}

	public TouchStick GetStickOrNull(string name)
	{
		return null;
	}

	private TouchStick GetBlankStick()
	{
		return null;
	}

	public int GetZoneCount()
	{
		return 0;
	}

	public int GetZoneId(string name)
	{
		return 0;
	}

	public TouchZone GetZone(int id)
	{
		return null;
	}

	public TouchZone GetZone(string name)
	{
		return null;
	}

	public TouchZone GetZoneOrNull(int id)
	{
		return null;
	}

	public TouchZone GetZoneOrNull(string name)
	{
		return null;
	}

	private TouchZone GetBlankZone()
	{
		return null;
	}

	public int GetControlCount()
	{
		return 0;
	}

	public TouchableControl GetControl(int id)
	{
		return null;
	}

	public float GetAxisEx(string name, out bool axisSupported)
	{
		axisSupported = default(bool);
		return 0f;
	}

	public float GetAxis(string name)
	{
		return 0f;
	}

	public float GetAxisRaw(string name)
	{
		return 0f;
	}

	public bool GetButton(string buttonName)
	{
		return false;
	}

	public bool GetButtonDown(string buttonName)
	{
		return false;
	}

	public bool GetButtonUp(string buttonName)
	{
		return false;
	}

	public bool GetButtonEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = default(bool);
		return false;
	}

	public bool GetButtonDownEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = default(bool);
		return false;
	}

	public bool GetButtonUpEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = default(bool);
		return false;
	}

	public bool GetKey(KeyCode keyCode)
	{
		return false;
	}

	public bool GetKeyDown(KeyCode keyCode)
	{
		return false;
	}

	public bool GetKeyUp(KeyCode keyCode)
	{
		return false;
	}

	public bool GetKeyEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool GetKeyDownEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool GetKeyUpEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool GetMouseButton(int i)
	{
		return false;
	}

	public bool GetMouseButtonDown(int i)
	{
		return false;
	}

	public bool GetMouseButtonUp(int i)
	{
		return false;
	}

	public Vector2 GetMousePos()
	{
		return default(Vector2);
	}

	public static Collider PickCollider(Vector2 screenPos, Camera cam, LayerMask layerMask)
	{
		return null;
	}

	private void InitIfNeeded()
	{
	}

	private void OnEnable()
	{
	}

	public static bool IsSupported()
	{
		return false;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void SetLayoutDirtyFlag()
	{
	}

	public void SetContentDirtyFlag()
	{
	}

	private void LayoutIfDirty()
	{
	}

	private int GetTouchableArrayElemId(TouchableControl[] carr, string name)
	{
		return 0;
	}

	private void Layout()
	{
	}

	private void ResetLayoutBoxes()
	{
	}

	private void PollDefaultTouchEvents()
	{
	}

	private void PollControllerInternal()
	{
	}

	public bool InternalOnTouchStart(int touchId, Vector2 touchPos)
	{
		return false;
	}

	public bool InternalOnTouchEnd(int touchId, Vector2 touchPos)
	{
		return false;
	}

	public bool InternalOnTouchMove(int touchId, Vector2 touchPos)
	{
		return false;
	}

	private void UpdateControllerInternal()
	{
	}

	private void DrawControllerGUIInternal()
	{
	}

	public void SetInternalMousePos(Vector2 pos, bool inGuiSpace = true)
	{
	}

	private void StartAlphaAnim(float targetAlpha, float time)
	{
	}

	public HitTestResult HitTestCircle(Vector2 cen, float rad, Vector2 touchPos, bool useFingerBuffer = true)
	{
		return default(HitTestResult);
	}

	public HitTestResult HitTestBox(Vector2 cen, Vector2 size, Vector2 touchPos, bool useFingerBuffer = true)
	{
		return default(HitTestResult);
	}

	public HitTestResult HitTestRect(Rect rect, Vector2 touchPos, bool useFingerBuffer = true)
	{
		return default(HitTestResult);
	}

	public void EndTouch(int touchId, TouchableControl ctrlToIgnore)
	{
	}

	public float GetScreenWidth()
	{
		return 0f;
	}

	public float GetScreenHeight()
	{
		return 0f;
	}

	public float GetScreenX(float xFactor)
	{
		return 0f;
	}

	public float GetScreenY(float yFactor)
	{
		return 0f;
	}

	public float CmToPixels(float cmVal)
	{
		return 0f;
	}

	public float PixelsToWorld(float pxVal)
	{
		return 0f;
	}

	public Rect NormalizedRectToPx(Rect nrect, bool respectLeftHandMode = true)
	{
		return default(Rect);
	}

	public float GetPreviewScale()
	{
		return 0f;
	}

	public Vector2 RightHandToScreen(Vector2 pos)
	{
		return default(Vector2);
	}

	public Rect RightHandToScreenRect(Rect rect)
	{
		return default(Rect);
	}

	private static Vector2 AnchorLeftover(Vector2 topLeftOfs, LayoutAnchor anchor, float maxMarginX = 0f, float maxMarginY = 0f, bool uniformMargins = false)
	{
		return default(Vector2);
	}

	public static float SlowDownEase(float t)
	{
		return 0f;
	}

	public static float SpeedUpEase(float t)
	{
		return 0f;
	}

	public static Color ScaleAlpha(Color c, float alphaScale)
	{
		return default(Color);
	}

	public static Rect GetCenImgRectAtPos(Vector2 pos, Texture2D img, float scale = 1f)
	{
		return default(Rect);
	}

	public static Rect GetCenRect(Vector2 pos, Vector2 size)
	{
		return default(Rect);
	}

	public static Rect GetCenRect(Vector2 pos, float size)
	{
		return default(Rect);
	}
}
