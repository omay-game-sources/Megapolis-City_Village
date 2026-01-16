using System;
using UnityEngine;

[Serializable]
public class TouchStick : TouchableControl
{
	public enum StickPosMode
	{
		FULL_ANALOG = 0,
		ANALOG_8WAY = 1,
		ANALOG_4WAY = 2,
		DIGITAL_8WAY = 3,
		DIGITAL_4WAY = 4
	}

	public enum StickDir
	{
		NEUTRAL = 0,
		U = 1,
		UR = 2,
		R = 3,
		DR = 4,
		D = 5,
		DL = 6,
		L = 7,
		UL = 8
	}

	public enum Vec3DMode
	{
		XZ = 0,
		XY = 1
	}

	private float safeAngle;

	public StickPosMode stickVis;

	public bool smoothReturn;

	public Vector2 posCm;

	public float sizeCm;

	private Vector2 layoutPosPx;

	private float layoutRadPx;

	private Vector2 posPx;

	private float radPx;

	public bool overrideAnimDuration;

	public float pressAnimDuration;

	public float releaseAnimDuration;

	public float disableAnimDuration;

	public float enableAnimDuration;

	public float hideAnimDuration;

	public float showAnimDuration;

	private AnimTimer animTimer;

	private TouchController.AnimFloat animHatScale;

	private TouchController.AnimFloat animBaseScale;

	private TouchController.AnimFloat animAlpha;

	private TouchController.AnimColor animHatColor;

	private TouchController.AnimColor animBaseColor;

	private bool dynamicFadeOutAnimPending;

	public bool keyboardEmu;

	public KeyCode keyUp;

	public KeyCode keyDown;

	public KeyCode keyLeft;

	public KeyCode keyRight;

	public bool dynamicMode;

	public int dynamicRegionPrio;

	public bool dynamicClamp;

	public float dynamicMaxRelativeSize;

	public float dynamicMarginCm;

	public float dynamicFadeOutDelay;

	public float dynamicFadeOutDuration;

	public Rect dynamicRegion;

	private Rect dynamicRegionPx;

	public bool dynamicAlwaysReset;

	private bool dynamicResetPos;

	public float hatMoveScale;

	public bool disableX;

	public bool disableY;

	private Vector2 touchStart;

	private int touchId;

	private bool touchVerified;

	private Vector2 pollPos;

	private float angle;

	private Vector2 posRaw;

	private Vector2 dirVec;

	private float tilt;

	private Vector2 displayPosStart;

	private Vector2 displayPos;

	private StickDir dir8way;

	private StickDir dir4way;

	private StickDir dir8wayPrev;

	private StickDir dir4wayPrev;

	private StickDir dir8wayLastNonNeutral;

	private StickDir dir4wayLastNonNeutral;

	private bool pressedCur;

	private bool pressedPrev;

	public Texture2D releasedHatImg;

	public Texture2D releasedBaseImg;

	public Texture2D pressedHatImg;

	public Texture2D pressedBaseImg;

	public bool overrideScale;

	public float releasedHatScale;

	public float pressedHatScale;

	public float disabledHatScale;

	public float releasedBaseScale;

	public float pressedBaseScale;

	public float disabledBaseScale;

	public bool overrideColors;

	public Color releasedHatColor;

	public Color releasedBaseColor;

	public Color pressedHatColor;

	public Color pressedBaseColor;

	public Color disabledHatColor;

	public Color disabledBaseColor;

	private bool touchCanceled;

	public bool enableGetKey;

	public KeyCode getKeyCodePress;

	public KeyCode getKeyCodePressAlt;

	public KeyCode getKeyCodeUp;

	public KeyCode getKeyCodeUpAlt;

	public KeyCode getKeyCodeDown;

	public KeyCode getKeyCodeDownAlt;

	public KeyCode getKeyCodeLeft;

	public KeyCode getKeyCodeLeftAlt;

	public KeyCode getKeyCodeRight;

	public KeyCode getKeyCodeRightAlt;

	public bool enableGetButton;

	public string getButtonName;

	public bool enableGetAxis;

	public string axisHorzName;

	public string axisVertName;

	public bool axisHorzFlip;

	public bool axisVertFlip;

	public bool codeCustomGUI;

	public bool codeCustomLayout;

	private const StickDir StickDirFirst = StickDir.U;

	private const StickDir StickDirLast = StickDir.UL;

	public bool dynamicVisible => false;

	public bool Pressed()
	{
		return false;
	}

	public bool JustPressed()
	{
		return false;
	}

	public bool JustReleased()
	{
		return false;
	}

	public float GetTilt()
	{
		return 0f;
	}

	public float GetAngle()
	{
		return 0f;
	}

	public Vector2 GetVec()
	{
		return default(Vector2);
	}

	public Vector2 GetNormalizedVec()
	{
		return default(Vector2);
	}

	public Vector2 GetVecEx(StickPosMode vis)
	{
		return default(Vector2);
	}

	public Vector3 GetVec3d(bool normalized, float orientByAngle)
	{
		return default(Vector3);
	}

	public Vector3 GetVec3d(Vec3DMode vecMode, bool normalized, float orientByAngle)
	{
		return default(Vector3);
	}

	public Vector3 GetVec3d(Vec3DMode vecMode, bool normalized)
	{
		return default(Vector3);
	}

	public StickDir GetDigitalDir(bool eightWayMode)
	{
		return default(StickDir);
	}

	public StickDir GetDigitalDir()
	{
		return default(StickDir);
	}

	public StickDir GetFourWayDir()
	{
		return default(StickDir);
	}

	public StickDir GetPrevDigitalDir(bool eightWayMode = true)
	{
		return default(StickDir);
	}

	public StickDir GetPrevDigitalDir()
	{
		return default(StickDir);
	}

	public StickDir GetPrevFourWayDir()
	{
		return default(StickDir);
	}

	public bool DigitalJustChanged(bool eightWayMode)
	{
		return false;
	}

	public bool DigitalJustChanged()
	{
		return false;
	}

	public bool FourWayJustChanged()
	{
		return false;
	}

	private static bool KeyCodeInDir(KeyCode keyCode, StickDir dir)
	{
		return false;
	}

	public float GetAxis(string name)
	{
		return 0f;
	}

	public float GetAxisEx(string name, out bool supported)
	{
		supported = default(bool);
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

	public bool GetKey(KeyCode key)
	{
		return false;
	}

	public bool GetKeyDown(KeyCode key)
	{
		return false;
	}

	public bool GetKeyUp(KeyCode key)
	{
		return false;
	}

	public bool GetKeyEx(KeyCode key, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool GetKeyDownEx(KeyCode key, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool GetKeyUpEx(KeyCode key, out bool keySupported)
	{
		keySupported = default(bool);
		return false;
	}

	public bool IsKeySupported(KeyCode key)
	{
		return false;
	}

	private bool CheckKeyCode(KeyCode key, StickDir dir)
	{
		return false;
	}

	public void SetDynamicMode(bool dynamicMode)
	{
	}

	public override void Enable(bool skipAnimation)
	{
	}

	public override void Disable(bool skipAnimation)
	{
	}

	public override void Show(bool skipAnim)
	{
	}

	public override void Hide(bool skipAnim)
	{
	}

	public void SetRect(Rect r)
	{
	}

	public override void ResetRect()
	{
	}

	public Rect GetRect(bool getAutoRect)
	{
		return default(Rect);
	}

	public Rect GetRect()
	{
		return default(Rect);
	}

	public Vector2 GetScreenPos()
	{
		return default(Vector2);
	}

	public float GetScreenRad()
	{
		return 0f;
	}

	public Rect GetHatDisplayRect(bool applyScale)
	{
		return default(Rect);
	}

	public Rect GetHatDisplayRect()
	{
		return default(Rect);
	}

	public Rect GetBaseDisplayRect(bool applyScale = true)
	{
		return default(Rect);
	}

	public Rect GetBaseDisplayRect()
	{
		return default(Rect);
	}

	public Color GetHatColor()
	{
		return default(Color);
	}

	public Color GetBaseColor()
	{
		return default(Color);
	}

	public int GetGUIDepth()
	{
		return 0;
	}

	public Texture2D GetBaseDisplayTex()
	{
		return null;
	}

	public Texture2D GetHatDisplayTex()
	{
		return null;
	}

	public static bool IsDiagonalAxis(StickDir dir)
	{
		return false;
	}

	public static float GetDirCodeAngle(StickDir d)
	{
		return 0f;
	}

	public static StickDir GetDirCodeFromAngle(float ang, bool as8way)
	{
		return default(StickDir);
	}

	private void AnimateParams(float hatScale, float baseScale, Color hatColor, Color baseColor, float alpha, float duration)
	{
	}

	public override void Init(TouchController joy)
	{
	}

	public override void OnReset()
	{
	}

	public static Vector2 InternalToScreenPos(Vector2 internalStickPos)
	{
		return default(Vector2);
	}

	private void SetPollPos(Vector2 pos, bool screenPos)
	{
	}

	private void SetInternalPos(Vector2 pos)
	{
	}

	public override void OnPrePoll()
	{
	}

	public override void OnPostPoll()
	{
	}

	public override void ReleaseTouches()
	{
	}

	public override void TakeoverTouches(TouchableControl controlToUntouch)
	{
	}

	public override void OnUpdate()
	{
	}

	public override TouchController.HitTestResult HitTest(Vector2 pos, int touchId)
	{
		return default(TouchController.HitTestResult);
	}

	public override TouchController.EventResult OnTouchStart(int touchId, Vector2 touchPos)
	{
		return default(TouchController.EventResult);
	}

	public override TouchController.EventResult OnTouchEnd(int touchId, bool cancelMode = false)
	{
		return default(TouchController.EventResult);
	}

	public override TouchController.EventResult OnTouchMove(int touchId, Vector2 touchPos)
	{
		return default(TouchController.EventResult);
	}

	public override void OnLayoutAddContent()
	{
	}

	public override void OnLayout()
	{
	}

	public override void DrawGUI()
	{
	}

	private float CalculateDynamicRad()
	{
		return 0f;
	}

	private static Vector2 RotateVec2(Vector2 pos, float ang)
	{
		return default(Vector2);
	}

	private static float NormalizeAnglePositive(float a)
	{
		return 0f;
	}
}
