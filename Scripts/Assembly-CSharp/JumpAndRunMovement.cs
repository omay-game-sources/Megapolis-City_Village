using UnityEngine;

public class JumpAndRunMovement : MonoBehaviour
{
	public float Speed;

	public float JumpForce;

	private Animator m_Animator;

	private Rigidbody2D m_Body;

	private PhotonView m_PhotonView;

	private bool m_IsGrounded;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void UpdateFacingDirection()
	{
	}

	private void UpdateJumping()
	{
	}

	[PunRPC]
	private void DoJump()
	{
	}

	private void UpdateMovement()
	{
	}

	private void UpdateIsRunning()
	{
	}

	private void UpdateIsGrounded()
	{
	}
}
