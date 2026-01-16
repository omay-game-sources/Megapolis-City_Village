using Photon;
using UnityEngine;

public class CubeExtra : Photon.MonoBehaviour, IPunObservable
{
	public float Factor;

	private Vector3 latestCorrectPos;

	private Vector3 movementVector;

	private Vector3 errorVector;

	private double lastTime;

	public void Awake()
	{
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	public void Update()
	{
	}
}
