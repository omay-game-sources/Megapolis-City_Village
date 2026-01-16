using UnityEngine;
using UnityEngine.UI;

public class KillInfoItem : MonoBehaviour
{
	private RectTransform rt;

	private Transform xform;

	public Text info;

	public GameObject enemy;

	public GameObject self;

	private void Awake()
	{
	}

	private void OnDespawned()
	{
	}

	public void InitJoin(Transform target, string name)
	{
	}

	public void Init(Transform target, string name1, string name2, bool isPlayer)
	{
	}
}
