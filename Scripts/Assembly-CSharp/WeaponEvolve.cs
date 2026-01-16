using System.Collections;
using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class WeaponEvolve : MonoBehaviour
{
	public static WeaponEvolve Instance;

	public Transform axeLeft;

	public Transform axeRight;

	public Transform swordLeft;

	public Transform swordRight;

	public Transform shieldLeft;

	public Transform shieldRight;

	public Text infoLabel;

	public Text evolveLabel;

	public Text valueLabel;

	public Image fill;

	public AnimatedButton button;

	public GameObject cancel;

	public ParticleSystem shine;

	public GameObject leftWeapon { get; set; }

	public GameObject rightWeapon { get; set; }

	private void Awake()
	{
	}

	public void Click_Open()
	{
	}

	public void Click_Close()
	{
	}

	public void Click_Evolve()
	{
	}

	private IEnumerator EvolveRoutine()
	{
		return null;
	}
}
