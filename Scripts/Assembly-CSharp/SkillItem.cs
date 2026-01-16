using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class SkillItem : MonoBehaviour
{
	public Image icon;

	public new Text name;

	public Text level;

	public Text desc;

	public Text next;

	public AnimatedButton button;

	public Text price;

	public Transform root;

	public int lv { get; set; }

	public int type { get; set; }

	public void UpdatePrice(int cash)
	{
	}

	public void Click_Upgrade()
	{
	}
}
