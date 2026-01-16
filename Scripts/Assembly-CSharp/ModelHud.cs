using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ModelHud : MonoBehaviour
{
	private Transform xform;

	private Transform target;

	private Animator animator;

	private Camera cam;

	private int id;

	public GameObject root;

	public GameObject priceIcon;

	public GameObject cashIcon;

	public GameObject buy;

	public GameObject select;

	public GameObject task;

	public GameObject task2;

	public GameObject task3;

	public Text nameLabel;

	public Text priceLabel;

	public Text content;

	public Text content2;

	public Text content3;

	public Image bar2;

	public Text progress2;

	public GameObject on;

	public GameObject off;

	public float targetHeight;

	public float offset;

	public GameObject[] skills;

	public GameObject skillBorder;

	public Transform nameT;

	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		return null;
	}

	public void OnCenter(GameObject item)
	{
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}

	public void ShareSuccess()
	{
	}

	public void Buy()
	{
	}

	public void UpdatePrice(int price, int priceCash, int money, int cash)
	{
	}

	public void Init(Transform t, int i, bool selected, bool unlocked, string name, int price, int priceCash, int money, int cash, int share, int totalKills, int currentKills, int kills, int score, int time, int skillType)
	{
	}

	private void LateUpdate()
	{
	}
}
