using Photon;
using UnityEngine;

public class ThirdPersonNetwork : Photon.MonoBehaviour
{
	private ThirdPersonCamera cameraScript;

	private ThirdPersonController controllerScript;

	private bool firstTake;

	private Vector3 correctPlayerPos;

	private Quaternion correctPlayerRot;

	private void OnEnable()
	{
	}

	private void Awake()
	{
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	private void Update()
	{
	}
}
