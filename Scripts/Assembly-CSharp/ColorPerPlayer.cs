using Photon;
using UnityEngine;

public class ColorPerPlayer : PunBehaviour
{
	public Color[] Colors;

	public const string ColorProp = "pc";

	public bool ShowColorLabel;

	public Rect ColorLabelArea;

	public Texture2D img;

	public Color MyColor;

	private bool isInitialized;

	public bool ColorPicked { get; set; }

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void Init()
	{
	}

	private void OnDisable()
	{
	}

	private void Refresh()
	{
	}

	public override void OnJoinedRoom()
	{
	}

	public override void OnLeftRoom()
	{
	}

	public void Reset()
	{
	}

	private void OnGUI()
	{
	}
}
