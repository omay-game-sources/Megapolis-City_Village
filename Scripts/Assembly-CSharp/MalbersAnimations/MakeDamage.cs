using UnityEngine;

namespace MalbersAnimations
{
	public class MakeDamage : MonoBehaviour
	{
		public float damageMultiplier;

		private Collider _collider;

		public Collider Collider => null;

		private void Start()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}
	}
}
