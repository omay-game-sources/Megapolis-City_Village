using UnityEngine;

public class Fireball : MonoBehaviour
{
	public float velocity;

	public float force;

	public float radius;

	public GameObject explotion;

	protected GameObject owner;

	private Collider c;

	public GameObject Owner
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void EnableCollider()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}
}
