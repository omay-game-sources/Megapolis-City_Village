using UnityEngine;

public class MobileARPGPlayerMoveNEW : MonoBehaviour
{
	public int moveSpeed;

	public int rotationSpeed;

	public float distanceError;

	public float gravity;

	public float rayCastDisntance;

	public LayerMask layerMask;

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

	private bool overUI;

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
}
