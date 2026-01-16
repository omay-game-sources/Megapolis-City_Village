using UnityEngine;

namespace MalbersAnimations
{
	public class AttackTrigger : MonoBehaviour
	{
		public int index;

		public float damageMultiplier;

		public float PushForce;

		private Animal myAnimal;

		private IMDamagable enemy;

		private Collider _collider;

		public bool debug;

		public Color DebugColor;

		public Collider Collider => null;

		public void Start()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
