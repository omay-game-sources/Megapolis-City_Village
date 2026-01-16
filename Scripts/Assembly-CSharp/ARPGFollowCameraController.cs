using System.Collections.Generic;
using UnityEngine;

public class ARPGFollowCameraController : MonoBehaviour
{
	public Transform target;

	public Transform focus;

	public float startingDistance;

	public float maxDistance;

	public float minDistance;

	public float zoomSpeed;

	public float targetHeight;

	public float camRotationSpeed;

	public float rotationDamping;

	public float camXAngle;

	public bool fadeObjects;

	public List<int> layersToTransparent;

	public float alpha;

	private Transform myTransform;

	private Transform prevHit;

	private float minCameraAngle;

	private float maxCameraAngle;

	public Material fadeMaterial;

	private Material cacheMaterial;

	private void Start()
	{
	}

	public void SetTarget(Transform t)
	{
	}

	public void SetFocus(Transform t)
	{
	}

	private void LateUpdate()
	{
	}

	private void TargetRot()
	{
	}

	private void FocusRot()
	{
	}
}
