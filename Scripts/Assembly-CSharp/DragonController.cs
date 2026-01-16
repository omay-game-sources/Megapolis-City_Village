using System.Collections;
using MalbersAnimations.Utilities;
using Photon;
using UnityEngine;
using UnityEngine.AI;

public class DragonController : PunBehaviour
{
	public GameObject hitCollider;

	private Rigidbody body;

	private bool isDead;

	private LookAt look;

	private bool attacking;

	private bool chasing;

	public float moveSpeed;

	public int damagePerHit;

	public float maxLife;

	public float damageToRetreat;

	public float changeToRetreat;

	private float tempDamage;

	public float attackRate;

	public float attackRange;

	public float sensorRange;

	public float fireballSpeed;

	public Transform head;

	public Transform fireballPos;

	private AudioSource audio;

	public AudioClip roarClip;

	public AudioClip hurtClip;

	public AudioClip dieClip;

	public NavMeshAgent agent { get; set; }

	public Transform xform { get; set; }

	public CharacterAnimator target { get; set; }

	public Animator animator { get; set; }

	public float currentLife { get; set; }

	public BossHud hud { get; set; }

	public Vector3 m_LastPosition { get; set; }

	public Vector3 m_AnimatorMove { get; set; }

	public bool firstState { get; set; }

	private void Awake()
	{
	}

	private new void OnPhotonInstantiate(PhotonMessageInfo message)
	{
	}

	private void SearchTarget()
	{
	}

	private void Update()
	{
	}

	private void UpdateOwner()
	{
	}

	[PunRPC]
	public void LookOnline(int id)
	{
	}

	private void UpdateProxy()
	{
	}

	private void Retreat()
	{
	}

	private void Attack()
	{
	}

	[PunRPC]
	public void AttackOnline(int mt)
	{
	}

	private void CancelAttacking()
	{
	}

	public void RoarEvent()
	{
	}

	public void AttackEvent()
	{
	}

	[PunRPC]
	public void EventOnline(Vector3 pos, Quaternion rot, int mt)
	{
	}

	public void ApplyDamage(CharacterAnimator character, float dir, float height, Vector3 fwd, bool sword, bool fire, bool exp)
	{
	}

	[PunRPC]
	public void KillOnline(int mt)
	{
	}

	[PunRPC]
	public void HitOnline(bool hitR, float life, int mt)
	{
	}

	private IEnumerator DeadRoutine()
	{
		return null;
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
