using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragToMove : MonoBehaviour
{
	public float speed;

	public Transform[] cubes;

	public List<Vector3> PositionsQueue;

	private Vector3[] cubeStartPositions;

	private int nextPosIndex;

	private float lerpTime;

	private bool recording;

	public void Start()
	{
	}

	public void Update()
	{
	}

	public IEnumerator RecordMouse()
	{
		return null;
	}
}
