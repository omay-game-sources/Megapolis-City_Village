using UnityEngine;

public class ProjectileController : MonoBehaviour
{
	public bool bossAxe;

	private PlayerWeapon playerWeapon;

	private Transform xform;

	private bool isRage;

	public GameObject head;

	private Rigidbody rb;

	private int axeIndex;

	private AudioSource audioSource;

	private bool isFire;

	private MeshRenderer render;

	private ParticleSystem effect;

	public ParticleSystem exp;

	public float expRange;

	public SphereCollider collider;

	public bool isHost { get; set; }

	public CharacterAnimator character { get; set; }

	private void Awake()
	{
	}

	private void OnSpawned()
	{
	}

	public void Init(CharacterAnimator ca, int index, bool on, Vector3 v, bool host, bool fire, float size)
	{
	}

	private void BossAxeEnter(Collider other)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void Hide()
	{
	}

	private void BossHide()
	{
	}
}
