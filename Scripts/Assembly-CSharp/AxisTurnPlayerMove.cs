using UnityEngine;

public class AxisTurnPlayerMove : MonoBehaviour
{
	public float moveSpeed;

	public int rotationSpeed;

	public float gravity;

	public float jumpSpeed;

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

	private void animateCharacter(float zMovement)
	{
	}
}
