using UnityEngine;

public class bl_MMCompass : MonoBehaviour
{
	public Transform Target;

	[Space]
	public RectTransform CompassRoot;

	public RectTransform North;

	public RectTransform South;

	public RectTransform East;

	public RectTransform West;

	[HideInInspector]
	public int Grade;

	private int Opposite;

	private Transform t;

	private Transform m_Transform => null;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
