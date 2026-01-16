using Photon;
using UnityEngine;
using UnityEngine.UI;

namespace ExitGames.Demos.DemoAnimator
{
	public class Launcher : PunBehaviour
	{
		public GameObject controlPanel;

		public Text feedbackText;

		public byte maxPlayersPerRoom;

		public LoaderAnime loaderAnime;

		private bool isConnecting;

		private string _gameVersion;

		private void Awake()
		{
		}

		public void Connect()
		{
		}

		private void LogFeedback(string message)
		{
		}

		public override void OnConnectedToMaster()
		{
		}

		public override void OnPhotonRandomJoinFailed(object[] codeAndMsg)
		{
		}

		public override void OnDisconnectedFromPhoton()
		{
		}

		public override void OnJoinedRoom()
		{
		}
	}
}
