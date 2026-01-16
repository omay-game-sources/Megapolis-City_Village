using UnityEngine;

namespace Cinemachine.Examples
{
	public class CharacterMovement2D : MonoBehaviour
	{
		public KeyCode sprintJoystick;

		public KeyCode jumpJoystick;

		public KeyCode sprintKeyboard;

		public KeyCode jumpKeyboard;

		public float jumpVelocity;

		public float groundTolerance;

		public bool checkGroundForJump;

		private float speed;

		private bool isSprinting;

		private Animator anim;

		private Vector2 input;

		private float velocity;

		private bool headingleft;

		private Quaternion targetrot;

		private Rigidbody rigbody;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		public bool isGrounded()
		{
			return false;
		}
	}
}
