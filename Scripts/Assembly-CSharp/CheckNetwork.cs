using UnityEngine;

public class CheckNetwork : MonoBehaviour
{
	public static CheckNetwork Instance;

	public bool startCheck;

	public GameObject popup;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public bool Check()
	{
		return false;
	}

	public void Retry()
	{
	}
}
