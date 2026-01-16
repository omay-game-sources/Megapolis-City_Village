using UnityEngine;

public class HyperbitProjectileScript : MonoBehaviour
{
	public GameObject impactParticle;

	public GameObject projectileParticle;

	public GameObject muzzleParticle;

	public GameObject[] trailParticles;

	[HideInInspector]
	public Vector3 impactNormal;

	private bool hasCollided;

	private void Start()
	{
	}

	private void OnCollisionEnter(Collision hit)
	{
	}
}
