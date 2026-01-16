using UnityEngine;

public class AxisMousePlayerMove : MonoBehaviour
{
	public float moveSpeed;

	public int rotationSpeed;

	public float gravity;

	public float jumpSpeed;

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
