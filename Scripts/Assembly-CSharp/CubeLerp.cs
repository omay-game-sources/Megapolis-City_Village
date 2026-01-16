using Photon;
using UnityEngine;

public class CubeLerp : Photon.MonoBehaviour, IPunObservable
{
	private Vector3 latestCorrectPos;

	private Vector3 onUpdatePos;

	private float fraction;

	public void Start()
	{
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	public void Update()
	{
	}
}
