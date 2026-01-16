using UnityEngine;

public class PickupController : MonoBehaviour, IPunObservable
{
	public AnimationClip idleAnimation;

	public AnimationClip walkAnimation;

	public AnimationClip runAnimation;

	public AnimationClip jumpPoseAnimation;

	public float walkMaxAnimationSpeed;

	public float trotMaxAnimationSpeed;

	public float runMaxAnimationSpeed;

	public float jumpAnimationSpeed;

	public float landAnimationSpeed;

	private Animation _animation;

	public PickupCharacterState _characterState;

	public float walkSpeed;

	public float trotSpeed;

	public float runSpeed;

	public float inAirControlAcceleration;

	public float jumpHeight;

	public float gravity;

	public float speedSmoothing;

	public float rotateSpeed;

	public float trotAfterSeconds;

	public bool canJump;

	private float jumpRepeatTime;

	private float jumpTimeout;

	private float groundedTimeout;

	private float lockCameraTimer;

	private Vector3 moveDirection;

	private float verticalSpeed;

	private float moveSpeed;

	private CollisionFlags collisionFlags;

	private bool jumping;

	private bool jumpingReachedApex;

	private bool movingBack;

	private bool isMoving;

	private float walkTimeStart;

	private float lastJumpButtonTime;

	private float lastJumpTime;

	private Vector3 inAirVelocity;

	private float lastGroundedTime;

	private Vector3 velocity;

	private Vector3 lastPos;

	private Vector3 remotePosition;

	public bool isControllable;

	public bool DoRotate;

	public float RemoteSmoothing;

	public bool AssignAsTagObject;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	private void UpdateSmoothedMovementDirection()
	{
	}

	private void ApplyJumping()
	{
	}

	private void ApplyGravity()
	{
	}

	private float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return 0f;
	}

	private void DidJump()
	{
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	public float GetSpeed()
	{
		return 0f;
	}

	public bool IsJumping()
	{
		return false;
	}

	public bool IsGrounded()
	{
		return false;
	}

	public Vector3 GetDirection()
	{
		return default(Vector3);
	}

	public bool IsMovingBackwards()
	{
		return false;
	}

	public float GetLockCameraTimer()
	{
		return 0f;
	}

	public bool IsMoving()
	{
		return false;
	}

	public bool HasJumpReachedApex()
	{
		return false;
	}

	public bool IsGroundedWithTimeout()
	{
		return false;
	}

	public void Reset()
	{
	}
}
