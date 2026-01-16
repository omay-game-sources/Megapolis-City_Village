using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Oculus_NightVision2 : MonoBehaviour
{
	private string ShaderName;

	public Shader SCShader;

	public float FadeFX;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	private float[] Matrix9;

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

	private void OnDisable()
	{
	}
}
