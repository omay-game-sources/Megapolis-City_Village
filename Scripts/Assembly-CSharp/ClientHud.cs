using UnityEngine;
using UnityEngine.UI;

public class ClientHud : MonoBehaviour
{
	private Transform target;

	private Camera cam;

	public Text levelLabel;

	public Text nameLabel;

	private float targetHeight;

	public float offset;

	public Transform xform { get; set; }

	private void Awake()
	{
	}

	private void Reset()
	{
	}

	public void Init(Transform t, bool isPlayer, float height, string name, int level, int tid)
	{
	}

	public void UpdateLevel(int level)
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdatePos()
	{
	}
}
