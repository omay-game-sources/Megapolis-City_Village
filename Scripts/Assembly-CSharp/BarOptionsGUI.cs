using EnergyBarToolkit;
using UnityEngine;

[ExecuteInEditMode]
public class BarOptionsGUI : MonoBehaviour
{
	public const string FormatHelp = "Format Help:\r\n        \r\n{cur} - current int value\r\n{min} - minimal value\r\n{max} - maximum value\r\n{cur%} - current % value (0 - 100)\r\n{cur2%} - current % value with precision of tens (0.0 - 100.0)\r\n\r\nExamples:\r\n{cur}/{max} - 27/100\r\n{cur%} % - 27 %";

	public GameObject bar;

	public Rect position;

	public GUISkin skin;

	public bool allowBurn;

	public bool allowChangeBarColor;

	public bool changeBurnCollorAuto;

	public bool allowChangeDirection;

	private EnergyBar energyBar;

	private EnergyBarRenderer energyBarRenderer;

	private void Start()
	{
	}

	private void OnGUI()
	{
	}
}
