using UnityEngine;
using UnityEngine.UI;

public class BossHud : MonoBehaviour
{
	private Camera cam;

	public GameObject bar;

	public GameObject arrow;

	public Image blood;

	public float targetHeight;

	public float offset;

	public Transform xform { get; set; }

	public Transform target { get; set; }

	private void Awake()
	{
	}

	private void Reset()
	{
	}

	public void UpdateValue(float value)
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdatePos()
	{
	}
}
