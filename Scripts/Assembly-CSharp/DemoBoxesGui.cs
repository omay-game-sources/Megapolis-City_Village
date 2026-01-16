using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DemoBoxesGui : MonoBehaviour
{
	public bool HideUI;

	public Text GuiTextForTips;

	private int tipsIndex;

	private readonly string[] tips;

	private const float TimePerTip = 3f;

	private float timeSinceLastTip;

	private const float FadeSpeedForTip = 0.05f;

	private void Update()
	{
	}

	public IEnumerator SwapTip()
	{
		return null;
	}

	private void OnGUI()
	{
	}
}
