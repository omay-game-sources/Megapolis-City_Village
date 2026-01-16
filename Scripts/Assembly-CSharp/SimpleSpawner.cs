using System.Collections;
using UnityEngine;

public class SimpleSpawner : MonoBehaviour
{
	public string poolName;

	public Transform testPrefab;

	public int spawnAmount;

	public float spawnInterval;

	public string particlesPoolName;

	public ParticleSystem particleSystemPrefab;

	private void Start()
	{
	}

	private IEnumerator ParticleSpawner()
	{
		return null;
	}

	private IEnumerator Spawner()
	{
		return null;
	}

	private IEnumerator Despawner()
	{
		return null;
	}
}
