using System;
using UnityEngine;

[Obsolete]
public class MobileAxisMousePlayerMove : MonoBehaviour
{
	public float moveSpeed;

	public int rotationSpeed;

	public float gravity;

	public float jumpSpeed;

	public MyJoystick myJoystickLeft;

	public MyJoystick myJoystickRight;

	public MobileARPGBaseCameraController mobileCameraController;

	public GUITexture jumpButton;

	private Camera myCamera;

	private Transform myTransform;

	private CharacterController controller;

	private Animator animator;

	private Vector3 moveDirection;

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

	private void animateCharacter(float xMovement, float zMovement)
	{
	}
}
