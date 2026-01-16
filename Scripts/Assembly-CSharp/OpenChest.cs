using UnityEngine;
using UnityEngine.UI;

public class OpenChest : MonoBehaviour
{
	public static OpenChest Instance;

	public Transform axeRoot;

	public Transform swordRoot;

	public Transform shieldRoot;

	public Text valueLabel;

	public Text addLabel;

	public Image fill;

	private GameObject weapon;

	private void Awake()
	{
	}

	public void ShowWeapon(int chest)
	{
	}

	public void Click_Close()
	{
	}
}
