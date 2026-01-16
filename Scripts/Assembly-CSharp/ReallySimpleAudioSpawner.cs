using System.Collections;
using PathologicalGames;
using UnityEngine;

public class ReallySimpleAudioSpawner : MonoBehaviour
{
	public AudioSource prefab;

	public AudioSource musicPrefab;

	public float spawnInterval;

	private SpawnPool pool;

	private void Start()
	{
	}

	private IEnumerator MusicSpawner()
	{
		return null;
	}

	private IEnumerator Spawner()
	{
		return null;
	}
}
