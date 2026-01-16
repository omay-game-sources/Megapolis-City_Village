using UnityEngine;

namespace HyperbitArsenal
{
	public class HyperbitFireProjectile : MonoBehaviour
	{
		private RaycastHit hit;

		public GameObject[] projectiles;

		public Transform spawnPosition;

		[HideInInspector]
		public int currentProjectile;

		public float speed;

		private HyperbitButtonScript selectedProjectileButton;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void nextEffect()
		{
		}

		public void previousEffect()
		{
		}

		public void AdjustSpeed(float newSpeed)
		{
		}
	}
}
