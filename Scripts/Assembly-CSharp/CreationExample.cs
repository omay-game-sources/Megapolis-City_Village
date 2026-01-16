using System.Collections;
using PathologicalGames;
using UnityEngine;

public class CreationExample : MonoBehaviour
{
	public Transform testPrefab;

	public string poolName;

	public int spawnAmount;

	public float spawnInterval;

	private SpawnPool pool;

	private void Start()
	{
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
