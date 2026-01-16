using UnityEngine;
using UnityEngine.AI;

public class ARPGPlayerNavMove : MonoBehaviour
{
	public int moveSpeed;

	public int rotationSpeed;

	public int acceleration;

	public float distanceError;

	public float gravity;

	public float rayCastDisntance;

	public LayerMask layerMask;

	public Rect guiRect;

	public bool guiRectYFromBottom;

	private Camera myCamera;

	private Transform myTransform;

	private Vector3 currentMoveToPos;

	private bool hasTargetPosition;

	private NavMeshAgent navMeshAgent;

	private Animator animator;

	private bool buttonDown;

	private void Start()
	{
	}

	public void Update()
	{
	}

	public void MoveToPosition(Vector3 target)
	{
	}

	public void TeleportToPosition(Vector3 target)
	{
	}

	public static bool isMouseHovering(Vector3 pos, Rect rect, bool yFromBottom)
	{
		return false;
	}
}
