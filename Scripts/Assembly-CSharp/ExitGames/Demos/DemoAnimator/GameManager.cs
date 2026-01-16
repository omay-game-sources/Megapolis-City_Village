using Photon;
using UnityEngine;

namespace ExitGames.Demos.DemoAnimator
{
	public class GameManager : PunBehaviour
	{
		public static GameManager Instance;

		public GameObject playerPrefab;

		private GameObject instance;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public override void OnPhotonPlayerConnected(PhotonPlayer other)
		{
		}

		public override void OnPhotonPlayerDisconnected(PhotonPlayer other)
		{
		}

		public override void OnLeftRoom()
		{
		}

		public void LeaveRoom()
		{
		}

		public void QuitApplication()
		{
		}

		private void LoadArena()
		{
		}
	}
}
