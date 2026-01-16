using UnityEngine;

public class PlayerModel : MonoBehaviour
{
	public bool female;

	public Animator animator;

	private CameraEffect effect;

	public GameObject shieldRoot;

	public GameObject backShieldRoot;

	public GameObject swordRoot;

	public GameObject sheathRoot;

	public GameObject attackPoint;

	public GameObject attackRoot;

	public GameObject reloadRoot;

	public GameObject hitHeadFront;

	public GameObject hitHeadBack;

	public GameObject hitBodyFront;

	public GameObject hitBodyBack;

	public Renderer render;

	public ParticleSystem burn;

	public ParticleSystem slash;

	public ParticleSystem slashSparks;

	public AudioClip gruntClip;

	public AudioClip bloodClip;

	public AudioClip[] deathClips;

	private MeshRenderer axeRender;

	private MeshRenderer reloadRender;

	private ParticleSystem axeEffect;

	private ParticleSystem reloadEffect;

	private PlayerWeapon attackWeapon;

	private PlayerWeapon reloadWeapon;

	private PlayerWeapon swordWeapon;

	private PlayerWeapon sheathWeapon;

	private PlayerWeapon shieldWeapon;

	private PlayerWeapon backWeapon;

	public bool isMenu { get; set; }

	public CharacterAnimator character { get; set; }

	public PlayerWeapon headAxeFront { get; set; }

	public PlayerWeapon headAxeBack { get; set; }

	public PlayerWeapon bodyAxeFront { get; set; }

	public PlayerWeapon bodyAxeBack { get; set; }

	public int axeIndex { get; set; }

	public int shieldIndex { get; set; }

	public AudioSource audioSource { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void InitWeapons(int axeIndex, int swordIndex, int shieldIndex)
	{
	}

	public void UpdateWeapons(int axeIndex, int swordIndex, int shieldIndex)
	{
	}

	public void Menu()
	{
	}

	public void AxeMenu()
	{
	}

	public void SwordMenu()
	{
	}

	public void ShieldMenu()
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

	public void Attack()
	{
	}

	public void BloodSound()
	{
	}

	public void DeathSound()
	{
	}

	public void GruntSound()
	{
	}

	public void SwordStart()
	{
	}

	public void FireOn()
	{
	}

	public void FireOff()
	{
	}
}
