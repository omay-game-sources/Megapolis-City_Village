using System;
using UnityEngine;

[Obsolete]
public class MobileAxisTurnPlayerMove : MonoBehaviour
{
	public float moveSpeed;

	public int rotationSpeed;

	public float gravity;

	public float jumpSpeed;

	public MyJoystick myJoystick;

	public MobileARPGBaseCameraController mobileCameraController;

	public GUITexture jumpButton;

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

	private void animateCharacter(float zMovement, float xMovement)
	{
	}
}
