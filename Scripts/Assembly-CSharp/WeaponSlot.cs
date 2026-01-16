using UnityEngine;
using UnityEngine.UI;

public class WeaponSlot : MonoBehaviour
{
	public Image icon;

	public GameObject block;

	public GameObject selected;

	public GameObject equiped;

	public GameObject progress;

	public Image fill;

	public GameObject full;

	public Text value;

	public GameObject alert;

	public int index { get; set; }

	public int type { get; set; }

	public void OnSelect(bool on)
	{
	}
}
