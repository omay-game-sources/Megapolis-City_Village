using Photon;
using UnityEngine;

public class PickupCamera : Photon.MonoBehaviour
{
	public Transform cameraTransform;

	private Transform _target;

	public float distance;

	public float height;

	public float angularSmoothLag;

	public float angularMaxSpeed;

	public float heightSmoothLag;

	public float snapSmoothLag;

	public float snapMaxSpeed;

	public float clampHeadPositionScreenSpace;

	public float lockCameraTimeout;

	private Vector3 headOffset;

	private Vector3 centerOffset;

	private float heightVelocity;

	private float angleVelocity;

	private bool snap;

	private PickupController controller;

	private float targetHeight;

	private Camera m_CameraTransformCamera;

	private void OnEnable()
	{
	}

	private void DebugDrawStuff()
	{
	}

	private float AngleDistance(float a, float b)
	{
		return 0f;
	}

	private void Apply(Transform dummyTarget, Vector3 dummyCenter)
	{
	}

	private void LateUpdate()
	{
	}

	private void Cut(Transform dummyTarget, Vector3 dummyCenter)
	{
	}

	private void SetUpRotation(Vector3 centerPos, Vector3 headPos)
	{
	}

	private Vector3 GetCenterOffset()
	{
		return default(Vector3);
	}
}
