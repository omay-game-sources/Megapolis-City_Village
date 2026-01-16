using System.Collections;
using Photon;
using UnityEngine;

public class OnClickFlashRpc : PunBehaviour
{
	private Material originalMaterial;

	private Color originalColor;

	private bool isFlashing;

	private void OnClick()
	{
	}

	[PunRPC]
	private IEnumerator Flash()
	{
		return null;
	}
}
