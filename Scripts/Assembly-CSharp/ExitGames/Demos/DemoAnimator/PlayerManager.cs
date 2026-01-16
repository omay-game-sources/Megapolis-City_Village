using Photon;
using UnityEngine;

namespace ExitGames.Demos.DemoAnimator
{
	public class PlayerManager : PunBehaviour, IPunObservable
	{
		public GameObject PlayerUiPrefab;

		public GameObject Beams;

		public float Health;

		public static GameObject LocalPlayerInstance;

		private bool IsFiring;

		public void Awake()
		{
		}

		public void Start()
		{
		}

		public void OnDisable()
		{
		}

		public void Update()
		{
		}

		public void OnTriggerEnter(Collider other)
		{
		}

		public void OnTriggerStay(Collider other)
		{
		}

		private void OnLevelWasLoaded(int level)
		{
		}

		private void CalledOnLevelWasLoaded(int level)
		{
		}

		private void ProcessInputs()
		{
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
		}
	}
}
