using UnityEngine;

namespace Cinemachine.Examples
{
	public class CharacterMovement : MonoBehaviour
	{
		public bool keepDirection;

		public float turnSpeed;

		public KeyCode sprintJoystick;

		public KeyCode sprintKeyboard;

		private float turnSpeedMultiplier;

		private float speed;

		private bool isSprinting;

		private Animator anim;

		private Vector3 targetDirection;

		private Vector2 input;

		private Quaternion freeRotation;

		private Camera mainCamera;

		private float velocity;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		public virtual void UpdateTargetDirection()
		{
		}
	}
}
