using UnityEngine;
using UnityEngine.UI;

public class TipHud : MonoBehaviour
{
	private Transform target;

	private Camera cam;

	public GameObject root;

	public GameObject content;

	public Text nameLabel;

	public Text descLabel;

	public Text levelLabel;

	private int level;

	private float targetHeight;

	public float offset;

	public Transform xform { get; set; }

	private void Awake()
	{
	}

	private void Reset()
	{
	}

	private void OnSpawned()
	{
	}

	private void OnDespawned()
	{
	}

	public void Init(Transform t, float height, string name, string desc, int requiredLevel, int currentLevel, bool on)
	{
	}

	public void Show(bool on)
	{
	}

	public void UpdateShield(string name, string desc, int requiredLevel, int currentLevel)
	{
	}

	public void Upgrade(int currentLevel)
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdatePos()
	{
	}
}
