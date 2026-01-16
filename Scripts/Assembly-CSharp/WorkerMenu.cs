using UnityEngine;

public class WorkerMenu : MonoBehaviour
{
	public GUISkin Skin;

	public Vector2 WidthAndHeight;

	private string roomName;

	private Vector2 scrollPos;

	private bool connectFailed;

	public static readonly string SceneNameMenu;

	public static readonly string SceneNameGame;

	private string errorDialog;

	private double timeToClearDialog;

	public string ErrorDialog
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public void Awake()
	{
	}

	public void OnGUI()
	{
	}

	public void OnJoinedRoom()
	{
	}

	public void OnPhotonCreateRoomFailed()
	{
	}

	public void OnPhotonJoinRoomFailed(object[] cause)
	{
	}

	public void OnPhotonRandomJoinFailed()
	{
	}

	public void OnCreatedRoom()
	{
	}

	public void OnDisconnectedFromPhoton()
	{
	}

	public void OnFailedToConnectToPhoton(object parameters)
	{
	}

	public void OnConnectedToMaster()
	{
	}
}
