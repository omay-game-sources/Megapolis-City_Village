using UnityEngine;

public class MobileARPGFollowCameraController : MobileARPGBaseCameraController
{
	public float rotationDamping;

	private Transform myTransform;

	private Transform prevHit;

	private float prevDistance;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}
