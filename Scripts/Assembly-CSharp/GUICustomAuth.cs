using UnityEngine;

public class GUICustomAuth : MonoBehaviour
{
	private enum GuiState
	{
		AuthOrNot = 0,
		AuthInput = 1,
		AuthHelp = 2,
		AuthFailed = 3
	}

	public Rect GuiRect;

	private string authName;

	private string authToken;

	private string authDebugMessage;

	private GuiState guiState;

	public GameObject RootOf3dButtons;

	public void Start()
	{
	}

	public void OnJoinedLobby()
	{
	}

	public void OnConnectedToMaster()
	{
	}

	public void OnCustomAuthenticationFailed(string debugMessage)
	{
	}

	public void SetStateAuthInput()
	{
	}

	public void SetStateAuthHelp()
	{
	}

	public void SetStateAuthOrNot()
	{
	}

	public void SetStateAuthFailed()
	{
	}

	public void ConnectWithNickname()
	{
	}

	private void OnGUI()
	{
	}
}
