using UnityEngine;

public class WFXDemoGUI : MonoBehaviour
{
	public struct HSBColor
	{
		public float h;

		public float s;

		public float b;

		public float a;

		public HSBColor(float h, float s, float b, float a)
		{
			this.h = 0f;
			this.s = 0f;
			this.b = 0f;
			this.a = 0f;
		}
	}

	public GameObject[] Prefabs;

	public Light Sun;

	public GameObject[] Weapons;

	public Texture HUETexture;

	private int currentNomber;

	private GameObject currentInstance;

	private GUIStyle guiStyleHeader;

	private float oldIntensity;

	private Color oldAmbientColor;

	private float dpiScale;

	private bool isDay;

	private float colorHUE;

	private int currentWeaponNomber;

	private GameObject currentWeaponInstance;

	private void Start()
	{
	}

	private void OnGUI()
	{
	}

	private void ChangeCurrent(int delta)
	{
	}

	private Color Hue(float H)
	{
		return default(Color);
	}

	public HSBColor ColorToHSV(Color color)
	{
		return default(HSBColor);
	}

	public Color HSVToColor(HSBColor hsbColor)
	{
		return default(Color);
	}

	private Material SetMatHUEColor(Material mat, string name, float hueColor)
	{
		return null;
	}

	private void ChangeColor()
	{
	}
}
