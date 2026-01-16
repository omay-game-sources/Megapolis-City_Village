using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blend2Camera_PhotoshopFilters : MonoBehaviour
{
	public enum filters
	{
		Darken = 0,
		Multiply = 1,
		ColorBurn = 2,
		LinearBurn = 3,
		DarkerColor = 4,
		Lighten = 5,
		Screen = 6,
		ColorDodge = 7,
		LinearDodge = 8,
		LighterColor = 9,
		Overlay = 10,
		SoftLight = 11,
		HardLight = 12,
		VividLight = 13,
		LinearLight = 14,
		PinLight = 15,
		HardMix = 16,
		Difference = 17,
		Exclusion = 18,
		Subtract = 19,
		Divide = 20,
		Hue = 21,
		Saturation = 22,
		Color = 23,
		Luminosity = 24
	}

	private string ShaderName;

	public Shader SCShader;

	public Camera Camera2;

	public filters filterchoice;

	private filters filterchoicememo;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float SwitchCameraToCamera2;

	public float BlendFX;

	private RenderTexture Camera2tex;

	private Material material => null;

	private void ChangeFilters()
	{
	}

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private void OnValidate()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
