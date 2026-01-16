using System.Collections;
using Photon;

public class OnClickDestroy : MonoBehaviour
{
	public bool DestroyByRpc;

	public void OnClick()
	{
	}

	[PunRPC]
	public IEnumerator DestroyRpc()
	{
		return null;
	}
}
