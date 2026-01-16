using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
	public static TutorialManager Instance;

	public Camera cam;

	public TutorialAI player;

	public TutorialAI enemy;

	public Transform p1;

	public Transform p2;

	public Transform p3;

	public Transform p4;

	public Transform p5;

	public float step1StartDelay;

	public float step1AttackDelay;

	public float step1PickDelay;

	public float step2StartDelay;

	public float step2MoveDelay;

	public float step3RollDelay;

	private int index;

	public GameObject[] images;

	public Text page;

	public GameObject rollButton;

	public GameObject attackButton;

	public GameObject closeButton;

	private void Awake()
	{
	}

	public void Reset()
	{
	}

	private void ShowPage()
	{
	}

	public void Close()
	{
	}

	private IEnumerator Step1()
	{
		return null;
	}

	private IEnumerator Step2()
	{
		return null;
	}

	private IEnumerator Step3()
	{
		return null;
	}
}
