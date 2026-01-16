using System.Collections.Generic;
using UnityEngine;

public class MobileARPGBaseCameraController : MonoBehaviour
{
	public Transform target;

	public float startingDistance;

	public float maxDistance;

	public float minDistance;

	public float zoomSpeed;

	public float camXAngle;

	public bool fadeObjects;

	public List<int> layersToTransparent;

	public float alpha;

	public float targetHeight;

	public bool pinchZoom;
}
