using UnityEngine;

public class ARPGPlayerMove : MonoBehaviour
{
	public int moveSpeed;

	public int rotationSpeed;

	public float distanceError;

	public float gravity;

	public float rayCastDisntance;

	public LayerMask layerMask;

	public Rect guiRect;

	public bool guiRectYFromBottom;

	private Camera myCamera;

	private Transform myTransform;

	private Vector3 currentMoveToPos;

	private bool hasTargetPosition;

	private CharacterController controller;

	private Animator animator;

	private CollisionFlags collisionFlags;

	private bool buttonDown;

	private float verticalSpeed;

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

	public void MoveToPosition(Vector3 target)
	{
	}

	public void TeleportToPosition(Vector3 target)
	{
	}

	public static bool isMouseHovering(Vector3 pos, Rect rect, bool yFromBottom)
	{
		return false;
	}
}
