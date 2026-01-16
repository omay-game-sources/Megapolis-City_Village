using Photon;
using UnityEngine;

public class WorkerInGame : Photon.MonoBehaviour
{
	public Transform playerPrefab;

	public void Awake()
	{
	}

	public void OnGUI()
	{
	}

	public void OnMasterClientSwitched(PhotonPlayer player)
	{
	}

	public void OnLeftRoom()
	{
	}

	public void OnDisconnectedFromPhoton()
	{
	}

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
	}

	public void OnPhotonPlayerConnected(PhotonPlayer player)
	{
	}

	public void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
	}

	public void OnFailedToConnectToPhoton()
	{
	}
}
