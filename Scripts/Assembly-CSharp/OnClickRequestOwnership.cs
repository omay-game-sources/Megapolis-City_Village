using Photon;
using UnityEngine;

public class OnClickRequestOwnership : Photon.MonoBehaviour
{
	public void OnClick()
	{
	}

	[PunRPC]
	public void ColorRpc(Vector3 col)
	{
	}
}
