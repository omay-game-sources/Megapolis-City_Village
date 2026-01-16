using System.Collections;
using System.Collections.Generic;
using Photon;
using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerMenu : PunBehaviour
{
	public static MultiplayerMenu Instance;

	public int maxRoomDisplay;

	public float refreashRate;

	public PopupOpener loadingPopup;

	public Text message;

	public PopupOpener createPopup;

	public PopupOpener disconnectPopup;

	public InputField roomNameInput;

	public Text roomNameError;

	public AnimatedButton createRoomButton;

	public Material gray;

	public Material grayText;

	public GameObject roomPrefab;

	public RectTransform roomRoot;

	private List<RoomItem> itemList;

	public Text lobbyTitle;

	public Color fadeColor;

	private bool leave;

	public byte maxPlayers { get; set; }

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Start()
	{
	}

	public void BackToMenu()
	{
	}

	public void Click_Connect()
	{
	}

	public override void OnConnectedToMaster()
	{
	}

	public override void OnJoinedLobby()
	{
	}

	private IEnumerator RefreashRoom()
	{
		return null;
	}

	private void DisplayRoomList()
	{
	}

	public override void OnDisconnectedFromPhoton()
	{
	}

	public void Open_CreateRoom()
	{
	}

	public void Click_CreateRoom(Text roomName)
	{
	}

	public void Click_QuickMatch()
	{
	}

	private IEnumerator QuickMatchRoutine()
	{
		return null;
	}

	private void LoadLevel()
	{
	}

	private string GetNickname()
	{
		return null;
	}

	public void Click_JoinRoom(string roomName)
	{
	}

	public override void OnCreatedRoom()
	{
	}

	public override void OnPhotonCreateRoomFailed(object[] codeAndMsg)
	{
	}

	private RoomOptions GetRoomOptions(string creator)
	{
		return null;
	}

	public void ValidateText()
	{
	}

	public void SetGray(Transform t, bool on)
	{
	}
}
