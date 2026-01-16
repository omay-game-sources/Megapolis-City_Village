using UnityEngine;

public class LoginReward : MonoBehaviour
{
	public static LoginReward Instance;

	public int characterId;

	public int weaponId;

	public LoginRewardItem[] items;

	public GameObject button;

	private void Awake()
	{
	}

	public void Init()
	{
	}

	private void SetRewardIndex(int index, bool canClick)
	{
	}

	public void Click_Collect(int index)
	{
	}
}
