using UnityEngine;
using UnityEngine.UI;

namespace HyperbitArsenal
{
	public class HyperbitButtonScript : MonoBehaviour
	{
		public GameObject Button;

		private Text MyButtonText;

		private string projectileParticleName;

		private HyperbitFireProjectile effectScript;

		private HyperbitProjectileScript projectileScript;

		public float buttonsX;

		public float buttonsY;

		public float buttonsSizeX;

		public float buttonsSizeY;

		public float buttonsDistance;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void getProjectileNames()
		{
		}

		public bool overButton()
		{
			return false;
		}
	}
}
