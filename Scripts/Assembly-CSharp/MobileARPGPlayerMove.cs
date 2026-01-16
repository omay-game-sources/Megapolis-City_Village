using UnityEngine;

public class MobileARPGPlayerMove : MonoBehaviour
{
	public int moveSpeed;

	public int rotationSpeed;

	public float distanceError;

	public float gravity;

	public float rayCastDisntance;

	public LayerMask layerMask;

	public Rect[] guiPositions;

	public bool[] guiPositionsXFromRight;

	public bool[] guiPositionsYFromBottom;

	public float minMultiInputTouchWaitTime;

	private Camera myCamera;

	private Transform myTransform;

	private Vector3 currentMoveToPos;

	private bool hasTargetPosition;

	private CharacterController controller;

	private Animator animator;

	private CollisionFlags collisionFlags;

	private bool buttonDown;

	private float verticalSpeed;

	private float lastMultiInputTouch;

	private void Start()
	{
	}

	public void Update()
	{
	}

	private bool IsGrounded()
	{
		return false;
	}

	private void ApplyGravity()
	{
	}

	public static bool isTouchInGUI(Vector3 pos, Rect[] guiPositions, bool[] fromRight, bool[] fromBottom)
	{
		return false;
	}

	private static bool isTouchHovering(Vector3 pos, Rect rect, bool fromRight, bool fromBottom)
	{
		return false;
	}
}
