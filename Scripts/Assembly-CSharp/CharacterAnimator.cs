using System.Collections;
using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
	public bool online;

	public bool isBot;

	private PhotonTransformView transformView;

	private CharacterOnline characterOnline;

	private float ping;

	public bool isTutorial;

	public bool isPlayer;

	private CharacterInput input;

	private CharacterMotor motor;

	private float controllerSpeed;

	public float swordRange;

	public float swordRate;

	public float swordDelay;

	public float swordAnimTime;

	public float swordEventTime;

	public float attackRate;

	public float attackDelay;

	private float attackAnimTime;

	private float attackEventTime;

	public Transform attackPos;

	public GameObject projectile;

	public float projectileSpeed;

	public float projectileVertSpeed;

	public float projectileSize;

	public int swordRequirdLevel;

	public int shieldRequirdLevel;

	public int backRequirdLevel;

	public int fireRequirdLevel;

	public bool swordImmunity;

	public bool fireImmunity;

	public GameObject body;

	private int currentEnergy;

	public Material rageMat;

	private float currentRage;

	public float rageAdd;

	public float rageSpeed;

	public float rageFullSpeed;

	public int energyAdd;

	private float drownTime;

	private GameObject item;

	private PlayerWeapon itemWeapon;

	private Renderer[] skinRenderers;

	public PhotonView view { get; set; }

	public Transform xform { get; set; }

	public CharacterController controller { get; set; }

	public Collider collider { get; set; }

	public PlayerModel model { get; set; }

	public int energyLevel { get; set; }

	public int killEnergyLevel { get; set; }

	public int maxLevel { get; set; }

	public int bullet { get; set; }

	public bool hasShield { get; set; }

	public bool hasBackShield { get; set; }

	public bool hasSword { get; set; }

	public bool hasFire { get; set; }

	public bool hasHorse { get; set; }

	public bool hasSpear { get; set; }

	public bool hasArmor { get; set; }

	public CharacterAI ai { get; set; }

	public PlayerInfo info { get; set; }

	public ClientHud hud { get; set; }

	public bool isRage { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void Begin(bool revive = false)
	{
	}

	private void BodyDisabled(float delay)
	{
	}

	private void BodyEnabled()
	{
	}

	public bool IsAttacking()
	{
		return false;
	}

	public bool IsSwordAttacking()
	{
		return false;
	}

	public void Roll()
	{
	}

	[PunRPC]
	public void RollOnline()
	{
	}

	[PunRPC]
	public void AttackAnim(float ping)
	{
	}

	[PunRPC]
	public void SwordAnim(float ping)
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public void ActivateRage()
	{
	}

	[PunRPC]
	public void RageOn()
	{
	}

	public void DeactivateRage()
	{
	}

	[PunRPC]
	public void RageOff()
	{
	}

	[PunRPC]
	public void SwordOnline(Vector3 pos, PhotonMessageInfo message)
	{
	}

	private void SwordEventHandle(Vector3 pos)
	{
	}

	public bool SameTeam(PlayerInfo other)
	{
		return false;
	}

	[PunRPC]
	public void HitOnline(PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void EventOnline(int bu, bool fire, float moveSpeed, Vector3 pos, Quaternion rot, PhotonMessageInfo message)
	{
	}

	private void AttackEventHandle(float moveSpeed, Vector3 pos, Quaternion rot, float deltaTime = 0f)
	{
	}

	[PunRPC]
	public void AttackOnline(float moveSpeed, Vector3 pos, Quaternion rot, int bu, bool fire, PhotonMessageInfo message)
	{
	}

	private void FindNearbyItem()
	{
	}

	public void AttackStart()
	{
	}

	public void AttackEnd()
	{
	}

	public bool PickFire()
	{
		return false;
	}

	[PunRPC]
	public void PickFireOnline(PhotonMessageInfo message)
	{
	}

	public bool PickSword()
	{
		return false;
	}

	[PunRPC]
	public void PickSwordOnline(PhotonMessageInfo message)
	{
	}

	public bool PickShield()
	{
		return false;
	}

	[PunRPC]
	public void PickShieldOnline(PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void PickBackOnline(PhotonMessageInfo message)
	{
	}

	public bool Pickup()
	{
		return false;
	}

	[PunRPC]
	public void PickupOnline(int bu, PhotonMessageInfo message)
	{
	}

	public bool AddEnergy(int energy, bool kill)
	{
		return false;
	}

	[PunRPC]
	public void EnergyOnline(int level, int energy, bool up, bool kill, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void ShieldOnline(int blocks, PhotonMessageInfo message)
	{
	}

	[PunRPC]
	public void BackShieldOnline(int blocks, PhotonMessageInfo message)
	{
	}

	public void HitBoss()
	{
	}

	public void Win(int enemyLevel, int enemyScore, string enemyName, bool sword)
	{
	}

	[PunRPC]
	public void WinOnline(int score, int axeKills, int swordKills, string winner, string loser)
	{
	}

	public void Drown()
	{
	}

	[PunRPC]
	public void DrownOnline(int score, int kills, int mt)
	{
	}

	public void ApplyDamage(CharacterAnimator character, int axeIndex, float dir, float height, Vector3 fwd, bool sword, bool fire, bool exp)
	{
	}

	[PunRPC]
	public void SurvivalOnline(int count)
	{
	}

	private IEnumerator SurvivalEndRoutine(int rank)
	{
		return null;
	}

	[PunRPC]
	public void LossBoss(int mt)
	{
	}

	[PunRPC]
	public void DamageOnline(int axeIndex, int anim, int part, bool fire, int score, int kills, int mt)
	{
	}

	private IEnumerator DeadRoutine()
	{
		return null;
	}

	public void WarpPos()
	{
	}

	private void SetVisible(bool on)
	{
	}

	public void ReviveOnline(bool on)
	{
	}

	[PunRPC]
	public void OnlineSpawn(Vector3 pos, Quaternion rot, bool on)
	{
	}

	public void Grunt()
	{
	}

	public void Pick()
	{
	}

	public void Reload()
	{
	}
}
