using MalbersAnimations.Events;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class ColliderProxy : MonoBehaviour
	{
		[Space]
		public ColliderEvent OnTrigger_Enter;

		public ColliderEvent OnTrigger_Stay;

		public ColliderEvent OnTrigger_Exit;

		public CollisionEvent OnCollision_Enter;

		public CollisionEvent OnCollision_Stay;

		public CollisionEvent OnCollision_Exit;

		private void OnTriggerStay(Collider other)
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private void OnCollisionStay(Collision collisionInfo)
		{
		}

		private void OnCollisionExit(Collision collisionInfo)
		{
		}
	}
}
