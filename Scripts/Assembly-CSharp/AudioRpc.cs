using Photon;
using UnityEngine;

public class AudioRpc : Photon.MonoBehaviour
{
	public AudioClip marco;

	public AudioClip polo;

	private AudioSource m_Source;

	private void Awake()
	{
	}

	[PunRPC]
	private void Marco()
	{
	}

	[PunRPC]
	private void Polo()
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}
}
