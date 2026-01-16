using UnityEngine;

public class GameLogic : MonoBehaviour
{
	public static int playerWhoIsIt;

	private static PhotonView ScenePhotonView;

	public void Start()
	{
	}

	public void OnJoinedRoom()
	{
	}

	public void OnPhotonPlayerConnected(PhotonPlayer player)
	{
	}

	public static void TagPlayer(int playerID)
	{
	}

	[PunRPC]
	public void TaggedPlayer(int playerID)
	{
	}

	public void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
	}

	public void OnMasterClientSwitched()
	{
	}
}
