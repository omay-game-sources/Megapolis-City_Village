using UnityEngine;

public class RPGMovement : MonoBehaviour
{
	public float ForwardSpeed;

	public float BackwardSpeed;

	public float StrafeSpeed;

	public float RotateSpeed;

	private CharacterController m_CharacterController;

	private Vector3 m_LastPosition;

	private Animator m_Animator;

	private PhotonView m_PhotonView;

	private PhotonTransformView m_TransformView;

	private float m_AnimatorSpeed;

	private Vector3 m_CurrentMovement;

	private float m_CurrentTurnSpeed;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void UpdateAnimation()
	{
	}

	private void ResetSpeedValues()
	{
	}

	private void ApplySynchronizedValues()
	{
	}

	private void ApplyGravityToCharacterController()
	{
	}

	private void MoveCharacterController()
	{
	}

	private void UpdateForwardMovement()
	{
	}

	private void UpdateBackwardMovement()
	{
	}

	private void UpdateStrafeMovement()
	{
	}

	private void UpdateRotateMovement()
	{
	}
}
