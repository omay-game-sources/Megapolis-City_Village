using UnityEngine;

public class DemoOwnershipGui : MonoBehaviour
{
	public GUISkin Skin;

	public bool TransferOwnershipOnRequest;

	public void OnOwnershipRequest(object[] viewAndPlayer)
	{
	}

	public void OnOwnershipTransfered(object[] viewAndPlayers)
	{
	}

	public void OnGUI()
	{
	}

	private string GetColorName(int playerId)
	{
		return null;
	}
}
