using UnityEngine;

public class IdleRunJump : MonoBehaviour
{
	protected Animator animator;

	public float DirectionDampTime;

	public bool ApplyGravity;

	public float SynchronizedMaxSpeed;

	public float TurnSpeedModifier;

	public float SynchronizedTurnSpeed;

	public float SynchronizedSpeedAcceleration;

	protected PhotonView m_PhotonView;

	private PhotonTransformView m_TransformView;

	private float m_SpeedModifier;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
