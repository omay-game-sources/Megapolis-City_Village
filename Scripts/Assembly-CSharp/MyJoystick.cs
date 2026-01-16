using System;
using UnityEngine;

[Obsolete]
public class MyJoystick : MonoBehaviour
{
	public class Boundary
	{
		public Vector2 min;

		public Vector2 max;
	}

	private static MyJoystick[] joysticks;

	private static bool enumeratedJoysticks;

	private static float tapTimeDelta;

	public bool touchPad;

	public Rect touchZone;

	public Vector2 deadZone;

	public bool normalize;

	public Vector2 position;

	public int tapCount;

	private int lastFingerId;

	private float tapTimeWindow;

	private Vector2 fingerDownPos;

	private GUITexture gui;

	private Rect defaultRect;

	public Boundary guiBoundary;

	private Vector2 guiTouchOffset;

	private Vector2 guiCenter;

	public Rect getBoundary()
	{
		return default(Rect);
	}

	private void Start()
	{
	}

	private void Disable()
	{
	}

	private void ResetJoystick()
	{
	}

	public bool IsFingerDown()
	{
		return false;
	}

	private void LatchedFinger(int fingerId)
	{
	}

	private void Update()
	{
	}
}
