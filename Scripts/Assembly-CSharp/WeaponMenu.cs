using System.Collections.Generic;
using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class WeaponMenu : MonoBehaviour
{
	public static WeaponMenu Instance;

	public Transform axeRoot;

	public Transform swordRoot;

	public Transform shieldRoot;

	public GameObject weaponPrefab;

	public Text levelLabel;

	public Text propLabel;

	public GameObject upgradeRoot;

	public GameObject unlockTitleText;

	public GameObject upgradeTitleText;

	public GameObject unlockButtonText;

	public GameObject upgradeButtonText;

	public Text upgradeLabel;

	public Text pieceLabel;

	public Text priceLabel;

	public AnimatedButton upgradeButton;

	public AnimatedButton evolveButton;

	public AnimatedButton equipButton;

	public AnimatedButton pieceButton;

	public Text buyPieceInfoLabel;

	public Text buyPieceLabel;

	public Text buyPiecePrice;

	public GameObject upgradeAlert;

	public GameObject evolveAlert;

	public GameObject axeAlert;

	public GameObject swordAlert;

	public GameObject shieldAlert;

	public ToggleGroup group;

	private GameObject selected;

	public int index { get; set; }

	public int type { get; set; }

	public List<WeaponSlot> axeSlots { get; set; }

	public List<WeaponSlot> swordSlots { get; set; }

	public List<WeaponSlot> shieldSlots { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void UpdatePrice()
	{
	}

	public void Click_MorePiece()
	{
	}

	public void Click_BuyPiece()
	{
	}

	public void Click_Equip()
	{
	}

	public void Click_Upgrade()
	{
	}

	public void SaveEvolveData(WeaponData data)
	{
	}

	public void SaveData(WeaponData data)
	{
	}

	private WeaponSlot GetSlot()
	{
		return null;
	}

	public WeaponData GetData()
	{
		return null;
	}

	public void OnSelect(int index, int type, GameObject selected)
	{
	}

	public void UpdateWeaponInfo(WeaponData data)
	{
	}

	public string SetUpgradeText(WeaponData data)
	{
		return null;
	}

	public string SetEvolveText(WeaponData data)
	{
		return null;
	}

	public string SetPropText(WeaponData data)
	{
		return null;
	}

	public void SelectAxeTab(bool on)
	{
	}

	public void SelectSwordTab(bool on)
	{
	}

	public void SelectShieldTab(bool on)
	{
	}

	public void InitSlot()
	{
	}

	public void UpdateWeaponSlot(WeaponData data)
	{
	}

	public void UpdateSwordSlot(WeaponData data, int sindex)
	{
	}
}
