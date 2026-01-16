using Photon;
using UnityEngine;

public class CubeInter : Photon.MonoBehaviour, IPunObservable
{
	internal struct State
	{
		internal double timestamp;

		internal Vector3 pos;

		internal Quaternion rot;
	}

	private State[] m_BufferedState;

	private int m_TimestampCount;

	public double InterpolationDelay;

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	public void Update()
	{
	}
}
