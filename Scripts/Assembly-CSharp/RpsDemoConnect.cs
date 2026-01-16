using Photon;
using UnityEngine.UI;

public class RpsDemoConnect : PunBehaviour
{
	public InputField InputField;

	public string UserId;

	private string previousRoomPlayerPrefKey;

	public string previousRoom;

	private const string MainSceneName = "DemoRPS-Scene";

	private const string NickNamePlayerPrefsKey = "NickName";

	private void Start()
	{
	}

	public void ApplyUserIdAndConnect()
	{
	}

	public override void OnConnectedToMaster()
	{
	}

	public override void OnJoinedLobby()
	{
	}

	public override void OnPhotonRandomJoinFailed(object[] codeAndMsg)
	{
	}

	public override void OnJoinedRoom()
	{
	}

	public override void OnPhotonJoinRoomFailed(object[] codeAndMsg)
	{
	}

	public override void OnConnectionFail(DisconnectCause cause)
	{
	}

	public override void OnPhotonPlayerActivityChanged(PhotonPlayer otherPlayer)
	{
	}
}
