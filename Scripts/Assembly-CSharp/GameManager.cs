using System.Collections;
using System.Collections.Generic;
using PathologicalGames;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager Instance;

	public int matchTime;

	public bool online;

	public bool isTutorial;

	public bool isTeam;

	public bool isSurvival;

	public bool isBoss;

	public GameObject proxy;

	public GameObject owner;

	public int maxPlayer;

	public Transform spawnArea;

	public Transform[] team1SpawnPoints;

	public Transform[] team2SpawnPoints;

	public Transform bossArea;

	public int maxSword;

	public Transform swordPrefab;

	public int maxShield;

	public Transform shieldPrefab;

	public Transform shieldFlyPrefab;

	public int maxItem;

	public float itemSpawnRate;

	public int itemWave;

	public Transform itemPrefab;

	public int maxEnergy;

	public float energySpawnRate;

	public int energyWave;

	public Transform energyPrefab;

	public Transform playerEnergyPrefab;

	public int maxBarrel;

	public Transform barrelPrefab;

	public Transform stonePrefab;

	public Transform projectilePrefab;

	public Transform fireballPrefab;

	public AudioClip energyClip;

	public AudioClip itemClip;

	public AudioClip levelClip;

	public AudioClip rageClip;

	public AudioClip swordClip;

	public AudioClip shieldClip;

	public AudioClip axeClip;

	public AudioClip axeImpactClip;

	public AudioClip axeFireClip;

	public AudioClip axeFireImpactClip;

	public AudioClip dragonFireClip;

	public AudioClip dragonFireImpactClip;

	public float aiRange;

	public float aiIdleRange;

	public int fakePlayer;

	public bl_MiniMap miniMap;

	private bool floodStarted;

	private float floodStage;

	private float targetFloodHeight;

	private float nextFloodTime;

	public bool serverStarted { get; set; }

	public List<PlayerInfo> playerList { get; set; }

	public PlayerInfo playerInfo { get; set; }

	public List<Transform> spawnPoints { get; set; }

	public Vector3 dragonPos { get; set; }

	public Quaternion dragonRot { get; set; }

	public float dragonLife { get; set; }

	public int swordCount { get; set; }

	public int shieldCount { get; set; }

	public int itemCount { get; set; }

	public int energyCount { get; set; }

	public bool reviveUsed { get; set; }

	public SpawnPool pool { get; set; }

	public int startTime { get; set; }

	public int surviverCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int playerCount { get; set; }

	public bool ArenaMode { get; set; }

	public bool FirstKill { get; set; }

	public bool bossKilled { get; set; }

	public bool matchEnd { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void CreateBoss()
	{
	}

	private void Update()
	{
	}

	public void ServerStart()
	{
	}

	private IEnumerator FloodRoutine()
	{
		return null;
	}

	public void ServerStop()
	{
	}

	public void ClientStart(PhotonPlayer sender)
	{
	}

	[PunRPC]
	public void OnlineStart(string[] ids, int[] scores, int[] kills, int[] levels, int timer)
	{
	}

	private void CountDown()
	{
	}

	public void ShowScoreTable()
	{
	}

	public void ScoreTableNext()
	{
	}

	[PunRPC]
	public void EndOnline(bool killed)
	{
	}

	private void InitPlayers()
	{
	}

	private string SetPlayerAI(int i, CharacterAI ai)
	{
		return null;
	}

	public void UpdateLeaderboard()
	{
	}

	private void UpdatePlayerSurvival()
	{
	}

	public bool IsCloseToPlayer(Vector3 pos)
	{
		return false;
	}

	private void UpdateTimeRecord()
	{
	}

	public void UpdateKillRecord()
	{
	}

	private IEnumerator ItemRoutine()
	{
		return null;
	}

	private IEnumerator EnergyRoutine()
	{
		return null;
	}

	private IEnumerator EnemyRoutine(CharacterAnimator player)
	{
		return null;
	}

	private IEnumerator PlayerRoutine(bool revive)
	{
		return null;
	}

	public void SpawnPlayer(CharacterAnimator player)
	{
	}

	private IEnumerator EndMatchRoutine()
	{
		return null;
	}

	public void SpawnStone(Vector3 pos, Quaternion rot)
	{
	}

	public void SpawnSword(Vector3 pos)
	{
	}

	public void SpawnShield(Vector3 pos)
	{
	}

	public void SpawnItem(Vector3 pos)
	{
	}

	public void SpawnPlayerItem(Vector3 pos, Quaternion rot)
	{
	}

	public void SpawnShieldFly(Vector3 pos, Quaternion rot, int index)
	{
	}

	public void DespawnShieldFly(Transform go, float time)
	{
	}

	public void SpawnEnergy(Vector3 pos, Quaternion rot)
	{
	}

	public void SpawnPlayerEnergy(Vector3 pos, Quaternion rot, int wave)
	{
	}

	public void SpawnBarrelEnergy(Vector3 pos, int wave)
	{
	}

	public void SpawnBarrel(Vector3 pos)
	{
	}

	public Vector3 GetRandomSpawnPos()
	{
		return default(Vector3);
	}

	public Vector3 GetTeam1SpawnPos()
	{
		return default(Vector3);
	}

	public Vector3 GetTeam2SpawnPos()
	{
		return default(Vector3);
	}

	public Transform SpawnProjectile(Vector3 pos, Quaternion rot)
	{
		return null;
	}

	public Transform SpawnFireball(Vector3 pos, Quaternion rot)
	{
		return null;
	}

	public void Despawn(Transform go)
	{
	}

	public void Despawn(Transform go, float time)
	{
	}

	public void BarrelExplosion(Transform go, Vector3 fwd)
	{
	}

	public string RandomName()
	{
		return null;
	}

	public void Restart()
	{
	}

	public void Revive()
	{
	}

	public void NoRevive()
	{
	}
}
