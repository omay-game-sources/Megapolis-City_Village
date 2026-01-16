using System.Collections;
using System.Collections.Generic;
using Photon;
using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class OnlineGameLogic : PunBehaviour
{
	public static OnlineGameLogic Instance;

	private bool isBegin;

	public PopupOpener searchPopup;

	public PopupOpener hostLeavePopup;

	public PopupOpener reconnectPopup;

	public PopupOpener roomFailedPopup;

	public PopupOpener loadingPopup;

	public PopupOpener waitingPopup;

	public SceneTransition transition;

	[Separator]
	public Text searchLabel;

	public Image progress;

	public float searchTime;

	private float currentSearchTime;

	[Separator]
	public Text[] blueNames;

	public Image[] blueSlots;

	public Text[] redNames;

	public Image[] redSlots;

	public AnimatedButton changeTeamButton;

	[Separator]
	public Text floodLabel;

	public Text drownLabel;

	public Text playerCountLabel;

	public Button mapButton;

	public GameObject clickMapHint;

	public GameObject spawnPointIcon;

	public float mapSize;

	public Transform waterT;

	private Vector3 worldSpawnPos;

	public int teamID { get; set; }

	public int playerID { get; set; }

	public float deltaTime { get; set; }

	public List<OnlinePlayer> blueList { get; set; }

	public List<OnlinePlayer> redList { get; set; }

	public void Click_SpawnPoint()
	{
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void Start()
	{
	}

	private IEnumerator SearchRoutine()
	{
		return null;
	}

	private IEnumerator TeamBeginRoutine()
	{
		return null;
	}

	private IEnumerator SurvivalBeginRoutine()
	{
		return null;
	}

	private void UpdateSlots()
	{
	}

	private string[] BlueMessage()
	{
		return null;
	}

	private string[] RedMessage()
	{
		return null;
	}

	[PunRPC]
	public void ClientSearch(float s)
	{
	}

	[PunRPC]
	public void UpdatePlayerSlots(string[] blue, string[] red, int tid, int pid)
	{
	}

	public void Click_Retry()
	{
	}

	public override void OnLeftRoom()
	{
	}

	public override void OnJoinedRoom()
	{
	}

	public void Click_ChangeTeam()
	{
	}

	private void EnableChangeTeamButton()
	{
	}

	private void ServerRedTeamChange()
	{
	}

	private void ServerBlueTeamChange()
	{
	}

	private bool ServerChangeTeam(PhotonPlayer sender)
	{
		return false;
	}

	[PunRPC]
	public void ChangeTeam(PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void ChangeTeamComplete(bool success, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void TeamPlayerJoin(string name, string uid, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void SurvivalPlayerJoin(string name, string uid, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void JoinFailed(PhotonMessageInfo message)
	{
	}

	public override void OnPhotonJoinRoomFailed(object[] codeAndMsg)
	{
	}

	public void Click_Failed()
	{
	}

	public void Click_LeaveMatch()
	{
	}

	public override void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
	}

	public override void OnPhotonPlayerConnected(PhotonPlayer player)
	{
	}

	[PunRPC]
	public void ArenaBegin(PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void TeamBegin(string[] blue, string[] red, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void SurvivalBegin(PhotonMessageInfo message)
	{
	}

	private void CreateBots(int count)
	{
	}

	private void CreateTeamBots(int tid, List<OnlinePlayer> list)
	{
	}

	private void CreatePlayer()
	{
	}

	public string GetNickname()
	{
		return null;
	}

	public string RandomName()
	{
		return null;
	}

	public override void OnMasterClientSwitched(PhotonPlayer newMasterClient)
	{
	}

	private void CreateBotsOnMasterSwitch()
	{
	}
}
