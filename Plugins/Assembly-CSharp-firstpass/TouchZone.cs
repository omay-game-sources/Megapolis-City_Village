using System;
using UnityEngine;

[Serializable]
public class TouchZone : TouchableControl
{
	public enum GestureDetectionOrder
	{
		TWIST_PINCH_DRAG = 0,
		TWIST_DRAG_PINCH = 1,
		PINCH_TWIST_DRAG = 2,
		PINCH_DRAG_TWIST = 3,
		DRAG_TWIST_PINCH = 4,
		DRAG_PINCH_TWIST = 5
	}

	private class Finger
	{
		private TouchZone zone;

		public int touchId;

		public bool touchVerified;

		public Vector2 touchPos;

		public Vector2 startPos;

		public Vector2 posPrev;

		public Vector2 posCur;

		public float startTime;

		public bool moved;

		public bool justMoved;

		public bool prevState;

		public bool curState;

		public Vector2 extremeDragCurVec;

		public Vector2 extremeDragPrevVec;

		public float extremeDragCurDist;

		public float extremeDragPrevDist;

		public float lastMoveTime;

		public Vector2 dragVel;

		public bool endedMoved;

		public bool endedWasTapCanceled;

		public float endedStartTime;

		public float endedEndTime;

		public Vector2 endedDragVel;

		public Vector2 endedPosStart;

		public Vector2 endedPosEnd;

		public Vector2 endedExtremeDragVec;

		public float endedExtremeDragDist;

		private bool justTapped;

		private bool justDoubleTapped;

		private bool justDelayTapped;

		private bool waitForDelyedTap;

		private float lastTapTime;

		private bool nextTapCanBeDoubleTap;

		private Vector2 lastTapPos;

		private bool tapCanceled;

		public bool midFrameReleased;

		public bool midFramePressed;

		public bool pollInitialState;

		public bool pollReleasedInitial;

		public bool pollTouched;

		public bool pollReleased;

		public Vector2 pollPosEnd;

		public Vector2 pollPosStart;

		public Vector2 pollPosCur;

		public Finger(TouchZone tzone)
		{
		}

		public bool JustPressed(bool includeMidFramePress, bool includeMidFrameRelease)
		{
			return false;
		}

		public bool JustReleased(bool includeMidFramePress, bool includeMidFrameRelease)
		{
			return false;
		}

		public bool Pressed(bool includeMidFramePress, bool returnFalseOnMidFrameRelease)
		{
			return false;
		}

		public bool JustTapped(bool onlyOnce = false)
		{
			return false;
		}

		public bool JustDoubleTapped()
		{
			return false;
		}

		public Vector2 GetTapPos(TouchCoordSys cs)
		{
			return default(Vector2);
		}

		public void OnTouchStart(Vector2 startPos, Vector2 curPos)
		{
		}

		public void OnTouchEnd(Vector2 endPos)
		{
		}

		public void Reset()
		{
		}

		public void OnPrePoll()
		{
		}

		private void UpdateState(bool lastUpdateMode = false)
		{
		}

		public void PreUpdate()
		{
		}

		public void CancelTap()
		{
		}
	}

	public TouchController.ControlShape shape;

	public Vector2 posCm;

	public Vector2 sizeCm;

	public Rect regionRect;

	private Vector2 posPx;

	private Vector2 sizePx;

	private Vector2 layoutPosPx;

	private Vector2 layoutSizePx;

	private Rect screenRectPx;

	private Rect layoutRectPx;

	public bool enableSecondFinger;

	public bool nonExclusiveTouches;

	public bool strictTwoFingerStart;

	public bool freezeTwistWhenTooClose;

	public bool noPinchAfterDrag;

	public bool noPinchAfterTwist;

	public bool noTwistAfterDrag;

	public bool noTwistAfterPinch;

	public bool noDragAfterPinch;

	public bool noDragAfterTwist;

	public bool startPinchWhenTwisting;

	public bool startPinchWhenDragging;

	public bool startDragWhenPinching;

	public bool startDragWhenTwisting;

	public bool startTwistWhenDragging;

	public bool startTwistWhenPinching;

	public GestureDetectionOrder gestureDetectionOrder;

	public KeyCode debugKey;

	public Texture2D releasedImg;

	public Texture2D pressedImg;

	public bool overrideScale;

	public float releasedScale;

	public float pressedScale;

	public float disabledScale;

	public bool overrideColors;

	public Color releasedColor;

	public Color pressedColor;

	public Color disabledColor;

	public bool overrideAnimDuration;

	public float pressAnimDuration;

	public float releaseAnimDuration;

	public float disableAnimDuration;

	public float enableAnimDuration;

	public float showAnimDuration;

	public float hideAnimDuration;

	private AnimTimer animTimer;

	private TouchController.AnimFloat animScale;

	private TouchController.AnimColor animColor;

	private Finger fingerA;

	private Finger fingerB;

	private bool multiCur;

	private bool multiPrev;

	private bool multiMoved;

	private bool multiJustMoved;

	private bool multiMidFrameReleased;

	private bool multiMidFramePressed;

	private float multiStartTime;

	private Vector2 multiPosCur;

	private Vector2 multiPosPrev;

	private Vector2 multiPosStart;

	private float multiExtremeCurDist;

	private Vector2 multiExtremeCurVec;

	private float multiLastMoveTime;

	private Vector2 multiDragVel;

	private bool justMultiTapped;

	private bool justMultiDoubleTapped;

	private bool justMultiDelayTapped;

	private bool waitForMultiDelyedTap;

	private float lastMultiTapTime;

	private bool nextTapCanBeMultiDoubleTap;

	private Vector2 lastMultiTapPos;

	[NonSerialized]
	private float twistStartAbs;

	[NonSerialized]
	private float twistCurAbs;

	[NonSerialized]
	private float twistPrevAbs;

	[NonSerialized]
	private float twistCur;

	[NonSerialized]
	private float twistPrev;

	[NonSerialized]
	private float twistCurRaw;

	[NonSerialized]
	private float twistStartRaw;

	[NonSerialized]
	private float twistExtremeCur;

	[NonSerialized]
	private float twistLastMoveTime;

	[NonSerialized]
	private float twistVel;

	[NonSerialized]
	private float pinchDistStart;

	[NonSerialized]
	private float pinchCurDist;

	[NonSerialized]
	private float pinchPrevDist;

	[NonSerialized]
	private float pinchExtremeCurDist;

	[NonSerialized]
	private float pinchLastMoveTime;

	[NonSerialized]
	private float pinchDistVel;

	private bool endedMultiMoved;

	private bool endedTwistMoved;

	private bool endedPinchMoved;

	private float endedMultiStartTime;

	private float endedMultiEndTime;

	private float endedPinchDistStart;

	private float endedPinchDistEnd;

	private float endedPinchDistVel;

	private float endedTwistAngle;

	private float endedTwistVel;

	private Vector2 endedMultiPosStart;

	private Vector2 endedMultiPosEnd;

	private Vector2 endedMultiDragVel;

	private bool pollMultiInitialState;

	private bool pollMultiReleasedInitial;

	private bool pollMultiTouched;

	private bool pollMultiReleased;

	private Vector2 pollMultiPosEnd;

	private Vector2 pollMultiPosStart;

	private Vector2 pollMultiPosCur;

	private bool twistMoved;

	private bool twistJustMoved;

	private bool pinchMoved;

	private bool pinchJustMoved;

	private bool uniMoved;

	private bool uniJustMoved;

	private bool uniCur;

	private bool uniPrev;

	private float uniStartTime;

	private Vector2 uniPosCur;

	private Vector2 uniPosStart;

	private Vector2 uniTotalDragCur;

	private Vector2 uniTotalDragPrev;

	private float uniExtremeDragCurDist;

	private Vector2 uniExtremeDragCurVec;

	private float uniLastMoveTime;

	private Vector2 uniDragVel;

	private float endedUniStartTime;

	private float endedUniEndTime;

	private Vector2 endedUniPosStart;

	private Vector2 endedUniPosEnd;

	private Vector2 endedUniTotalDrag;

	private Vector2 endedUniDragVel;

	private bool endedUniMoved;

	private bool uniMidFrameReleased;

	private bool uniMidFramePressed;

	private bool pollUniInitialState;

	private bool pollUniReleasedInitial;

	private bool pollUniTouched;

	private bool pollUniReleased;

	private bool pollUniWaitForDblStart;

	private bool pollUniWaitForDblEnd;

	private Vector2 pollUniPosEnd;

	private Vector2 pollUniPosStart;

	private Vector2 pollUniPosCur;

	private Vector2 pollUniPosPrev;

	private Vector2 pollUniDeltaAccum;

	private Vector2 pollUniDblEndPos;

	private Vector2 pollUniDeltaAccumAtEnd;

	private bool touchCanceled;

	private const float MIN_PINCH_DIST_PX = 2f;

	private const float PIXEL_POS_EPSILON_SQR = 0.1f;

	private const float PIXEL_DIST_EPSILON = 0.1f;

	private const float TWIST_ANGLE_EPSILON = 0.5f;

	public bool enableGetKey;

	public KeyCode getKeyCode;

	public KeyCode getKeyCodeAlt;

	public KeyCode getKeyCodeMulti;

	public KeyCode getKeyCodeMultiAlt;

	public bool enableGetButton;

	public string getButtonName;

	public string getButtonMultiName;

	public bool emulateMouse;

	public bool mousePosFromFirstFinger;

	public bool enableGetAxis;

	public string axisHorzName;

	public string axisVertName;

	public bool axisHorzFlip;

	public bool axisVertFlip;

	public float axisValScale;

	public bool codeUniJustPressed;

	public bool codeUniPressed;

	public bool codeUniJustReleased;

	public bool codeUniJustDragged;

	public bool codeUniDragged;

	public bool codeUniReleasedDrag;

	public bool codeMultiJustPressed;

	public bool codeMultiPressed;

	public bool codeMultiJustReleased;

	public bool codeMultiJustDragged;

	public bool codeMultiDragged;

	public bool codeMultiReleasedDrag;

	public bool codeJustTwisted;

	public bool codeTwisted;

	public bool codeReleasedTwist;

	public bool codeJustPinched;

	public bool codePinched;

	public bool codeReleasedPinch;

	public bool codeSimpleTap;

	public bool codeSingleTap;

	public bool codeDoubleTap;

	public bool codeSimpleMultiTap;

	public bool codeMultiSingleTap;

	public bool codeMultiDoubleTap;

	public bool codeCustomGUI;

	public bool codeCustomLayout;

	public const int BOX_LEFT = 1;

	public const int BOX_CEN = 2;

	public const int BOX_RIGHT = 4;

	public const int BOX_TOP = 8;

	public const int BOX_MID = 16;

	public const int BOX_BOTTOM = 32;

	public const int BOX_TOP_LEFT = 9;

	public const int BOX_TOP_CEN = 10;

	public const int BOX_TOP_RIGHT = 12;

	public const int BOX_MID_LEFT = 17;

	public const int BOX_MID_CEN = 18;

	public const int BOX_MID_RIGHT = 20;

	public const int BOX_BOTTOM_LEFT = 33;

	public const int BOX_BOTTOM_CEN = 34;

	public const int BOX_BOTTOM_RIGHT = 36;

	public const int BOX_H_MASK = 7;

	public const int BOX_V_MASK = 56;

	private const float LONG_PRESS_MIN_DURATION = 1f;

	private Finger GetFinger(int i)
	{
		return null;
	}

	public bool Pressed(int fingerId, bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		return false;
	}

	public bool Pressed(int fingerId)
	{
		return false;
	}

	public bool UniPressed(bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		return false;
	}

	public bool UniPressed()
	{
		return false;
	}

	public bool MultiPressed(bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		return false;
	}

	public bool MultiPressed()
	{
		return false;
	}

	public bool JustPressed(int fingerId, bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustPressed(int fingerId)
	{
		return false;
	}

	public bool JustUniPressed(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustUniPressed()
	{
		return false;
	}

	public bool JustMultiPressed(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustMultiPressed()
	{
		return false;
	}

	public bool JustReleased(int fingerId, bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustReleased(int fingerId)
	{
		return false;
	}

	public bool JustUniReleased(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustUniReleased()
	{
		return false;
	}

	public bool JustMultiReleased(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return false;
	}

	public bool JustMultiReleased()
	{
		return false;
	}

	public bool JustMidFramePressed(int fingerId)
	{
		return false;
	}

	public bool JustMidFrameReleased(int fingerId)
	{
		return false;
	}

	public bool JustMidFrameUniPressed()
	{
		return false;
	}

	public bool JustMidFrameUniReleased()
	{
		return false;
	}

	public bool JustMidFrameMultiPressed()
	{
		return false;
	}

	public bool JustMidFrameMultiReleased()
	{
		return false;
	}

	public float GetTouchDuration(int fingerId)
	{
		return 0f;
	}

	public float GetUniTouchDuration()
	{
		return 0f;
	}

	public float GetMultiTouchDuration()
	{
		return 0f;
	}

	public Vector2 GetPos(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetPos(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetUniPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniPos()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiPos()
	{
		return default(Vector2);
	}

	public Vector2 GetStartPos(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetStartPos(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetUniStartPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniStartPos()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiStartPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiStartPos()
	{
		return default(Vector2);
	}

	public Vector2 GetDragVec(int fingerId, TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVec(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVec(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVec(int fingerId, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVecRaw(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVecRaw(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVec(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVec()
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVec(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVec(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVecRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVecRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVec(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVec()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVec(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVec(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVecRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVecRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDelta(int fingerId, TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDelta(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDelta(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDelta(int fingerId, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDeltaRaw(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetDragDeltaRaw(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDelta(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDelta()
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDelta(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDelta(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDeltaRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragDeltaRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDelta(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDelta()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDelta(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDelta(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDeltaRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragDeltaRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public bool Dragged(int fingerId)
	{
		return false;
	}

	public bool UniDragged()
	{
		return false;
	}

	public bool MultiDragged()
	{
		return false;
	}

	public bool JustDragged(int fingerId)
	{
		return false;
	}

	public bool JustUniDragged()
	{
		return false;
	}

	public bool JustMultiDragged()
	{
		return false;
	}

	public Vector2 GetDragVel(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetDragVel(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVel(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetUniDragVel()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVel(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiDragVel()
	{
		return default(Vector2);
	}

	public bool Twisted()
	{
		return false;
	}

	public bool JustTwisted()
	{
		return false;
	}

	public float GetTwistVel()
	{
		return 0f;
	}

	public float GetTotalTwist(bool raw)
	{
		return 0f;
	}

	public float GetTotalTwist()
	{
		return 0f;
	}

	public float GetTotalTwistRaw()
	{
		return 0f;
	}

	public float GetTwistDelta(bool raw)
	{
		return 0f;
	}

	public float GetTwistDelta()
	{
		return 0f;
	}

	public float GetTwistDeltaRaw()
	{
		return 0f;
	}

	public bool Pinched()
	{
		return false;
	}

	public bool JustPinched()
	{
		return false;
	}

	public float GetPinchDist(TouchCoordSys cs, bool raw)
	{
		return 0f;
	}

	public float GetPinchDist()
	{
		return 0f;
	}

	public float GetPinchDist(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetPinchDist(bool raw)
	{
		return 0f;
	}

	public float GetPinchDistRaw()
	{
		return 0f;
	}

	public float GetPinchDistRaw(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetPinchDistDelta(TouchCoordSys cs, bool raw)
	{
		return 0f;
	}

	public float GetPinchDistDelta()
	{
		return 0f;
	}

	public float GetPinchDistDelta(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetPinchDistDelta(bool raw)
	{
		return 0f;
	}

	public float GetPinchDistDeltaRaw()
	{
		return 0f;
	}

	public float GetPinchDistDeltaRaw(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetPinchScale(bool raw)
	{
		return 0f;
	}

	public float GetPinchScale()
	{
		return 0f;
	}

	public float GetPinchScaleRaw()
	{
		return 0f;
	}

	public float GetPinchRelativeScale(bool raw)
	{
		return 0f;
	}

	public float GetPinchRelativeScale()
	{
		return 0f;
	}

	public float GetPinchRelativeScaleRaw()
	{
		return 0f;
	}

	public float GetPinchDistVel()
	{
		return 0f;
	}

	public bool JustTapped()
	{
		return false;
	}

	public bool JustMultiTapped()
	{
		return false;
	}

	public bool JustSingleTapped()
	{
		return false;
	}

	public bool JustMultiSingleTapped()
	{
		return false;
	}

	public bool JustDoubleTapped()
	{
		return false;
	}

	public bool JustMultiDoubleTapped()
	{
		return false;
	}

	public bool JustLongTapped()
	{
		return false;
	}

	public bool JustLongPressed(int fingerId)
	{
		return false;
	}

	public bool JustUniLongPressed()
	{
		return false;
	}

	public bool JustMultiLongPressed()
	{
		return false;
	}

	public Vector2 GetTapPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetTapPos()
	{
		return default(Vector2);
	}

	public Vector2 GetMultiTapPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetMultiTapPos()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedStartPos(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedStartPos(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniStartPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniStartPos()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiStartPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiStartPos()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedEndPos(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedEndPos(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniEndPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniEndPos()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiEndPos(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiEndPos()
	{
		return default(Vector2);
	}

	public bool ReleasedDragged(int fingerId)
	{
		return false;
	}

	public bool ReleasedUniDragged()
	{
		return false;
	}

	public bool ReleasedMultiDragged()
	{
		return false;
	}

	public bool ReleasedMoved(int fingerId)
	{
		return false;
	}

	public bool ReleasedUniMoved()
	{
		return false;
	}

	public bool ReleasedMultiMoved()
	{
		return false;
	}

	public Vector2 GetReleasedDragVec(int fingerId, TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVec(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVec(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVec(int fingerId, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVecRaw(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVecRaw(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVec(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVec()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVec(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVec(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVecRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVecRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVec(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVec()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVec(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVec(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVecRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVecRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public float GetReleasedDuration(int fingerId)
	{
		return 0f;
	}

	public float GetReleasedUniDuration()
	{
		return 0f;
	}

	public float GetReleasedMultiDuration()
	{
		return 0f;
	}

	public Vector2 GetReleasedDragVel(int fingerId, TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVel(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVel(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVel(int fingerId, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVelRaw(int fingerId)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedDragVelRaw(int fingerId, TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVel(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVel()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVel(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVel(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVelRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedUniDragVelRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVel(TouchCoordSys cs, bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVel()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVel(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVel(bool raw)
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVelRaw()
	{
		return default(Vector2);
	}

	public Vector2 GetReleasedMultiDragVelRaw(TouchCoordSys cs)
	{
		return default(Vector2);
	}

	public bool ReleasedTwisted()
	{
		return false;
	}

	public bool ReleasedTwistMoved()
	{
		return false;
	}

	public float GetReleasedTwistAngle(bool raw)
	{
		return 0f;
	}

	public float GetReleasedTwistAngle()
	{
		return 0f;
	}

	public float GetReleasedTwistAngleRaw()
	{
		return 0f;
	}

	public float GetReleasedTwistVel(bool raw)
	{
		return 0f;
	}

	public float GetReleasedTwistVel()
	{
		return 0f;
	}

	public float GetReleasedTwistVelRaw()
	{
		return 0f;
	}

	public bool ReleasedPinched()
	{
		return false;
	}

	public bool ReleasedPinchMoved()
	{
		return false;
	}

	public float GetReleasedPinchScale(bool raw)
	{
		return 0f;
	}

	public float GetReleasedPinchScale()
	{
		return 0f;
	}

	public float GetReleasedPinchScaleRaw()
	{
		return 0f;
	}

	public float GetReleasedPinchStartDist(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetReleasedPinchStartDist()
	{
		return 0f;
	}

	public float GetReleasedPinchEndDist(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetReleasedPinchEndDist()
	{
		return 0f;
	}

	public float GetReleasedPinchDistVel(TouchCoordSys cs, bool raw)
	{
		return 0f;
	}

	public float GetReleasedPinchDistVel()
	{
		return 0f;
	}

	public float GetReleasedPinchDistVel(TouchCoordSys cs)
	{
		return 0f;
	}

	public float GetReleasedPinchDistVel(bool raw)
	{
		return 0f;
	}

	public float GetReleasedPinchDistVelRaw()
	{
		return 0f;
	}

	public float GetReleasedPinchDistVelRaw(TouchCoordSys cs)
	{
		return 0f;
	}

	public void TotalTakeover()
	{
	}

	public override void Enable(bool skipAnimation)
	{
	}

	public override void Disable(bool skipAnim)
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

	public Rect GetDisplayRect(bool applyScale)
	{
		return default(Rect);
	}

	public Rect GetDisplayRect()
	{
		return default(Rect);
	}

	public Color GetColor()
	{
		return default(Color);
	}

	public int GetGUIDepth()
	{
		return 0;
	}

	public Texture2D GetDisplayTex()
	{
		return null;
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

	public float GetAxis(string axisName)
	{
		return 0f;
	}

	public float GetAxisEx(string axisName, out bool supported)
	{
		supported = default(bool);
		return 0f;
	}

	public static int GetBoxPortion(int horzSections, int vertSections, Vector2 normalizedPos)
	{
		return 0;
	}

	public override void Init(TouchController joy)
	{
	}

	public int GetFingerNum()
	{
		return 0;
	}

	private void AnimateParams(float scale, Color color, float duration)
	{
	}

	public override void OnReset()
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

	private void OnMultiStart(Vector2 startPos, Vector2 curPos)
	{
	}

	private void OnMultiEnd(Vector2 endPos)
	{
	}

	private void OnUniStart(Vector2 startPos, Vector2 curPos)
	{
	}

	private void OnUniEnd(Vector2 endPos, Vector2 endDeltaAccum)
	{
	}

	private void OnPinchStart()
	{
	}

	private void OnTwistStart()
	{
	}

	private void OnMultiDragStart()
	{
	}

	private void UpdateUniTouchState(bool lastUpdateMode = false)
	{
	}

	private void UpdateMultiTouchState(bool lastUpdateMode = false)
	{
	}

	public override void OnUpdate()
	{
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

	public override void TakeoverTouches(TouchableControl controlToUntouch)
	{
	}

	public bool MultiTouchPossible()
	{
		return false;
	}

	public override TouchController.HitTestResult HitTest(Vector2 touchPos, int touchId)
	{
		return default(TouchController.HitTestResult);
	}

	public override TouchController.EventResult OnTouchStart(int touchId, Vector2 pos)
	{
		return default(TouchController.EventResult);
	}

	public override TouchController.EventResult OnTouchEnd(int touchId, bool canceled = false)
	{
		return default(TouchController.EventResult);
	}

	public override TouchController.EventResult OnTouchMove(int touchId, Vector2 pos)
	{
		return default(TouchController.EventResult);
	}

	private Vector2 GetCenterPos()
	{
		return default(Vector2);
	}

	private float GetFingerDist()
	{
		return 0f;
	}

	private float GetFingerAbsAngle(float lastAngle = 0f)
	{
		return 0f;
	}

	private Vector2 TransformPos(Vector2 screenPosPx, TouchCoordSys posType, bool deltaMode)
	{
		return default(Vector2);
	}

	private float TransformPos(float screenPosPx, TouchCoordSys posType)
	{
		return 0f;
	}

	private float TransformPosX(float screenPosPx, TouchCoordSys posType)
	{
		return 0f;
	}

	private float TransformPosY(float screenPosPx, TouchCoordSys posType)
	{
		return 0f;
	}

	public static bool PxPosEquals(Vector2 p0, Vector2 p1)
	{
		return false;
	}

	public static bool PxDistEquals(float d0, float d1)
	{
		return false;
	}

	public static bool TwistAngleEquals(float a0, float a1)
	{
		return false;
	}
}
