using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_FX_Drunk : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	[HideInInspector]
	public float Value;

	public float Speed;

	public float Wavy;

	public float Distortion;

	public float DistortionWave;

	public float Fade;

	public float ColoredSaturate;

	public float ColoredChange;

	public float ChangeRed;

	public float ChangeGreen;

	public float ChangeBlue;

	private Material material => null;

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}
}
