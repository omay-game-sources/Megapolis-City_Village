using UnityEngine;

public class FireballController : MonoBehaviour
{
	private Transform xform;

	public GameObject head;

	public ParticleSystem trail;

	private Rigidbody rb;

	private AudioSource audioSource;

	public ParticleSystem exp;

	public float expRange;

	public bool isHost { get; set; }

	private void Awake()
	{
	}

	private void OnSpawned()
	{
	}

	public void Init(Vector3 v, bool host)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void Hide()
	{
	}
}
