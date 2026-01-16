using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Oculus_NightVision5 : MonoBehaviour
{
	private string ShaderName;

	public Shader SCShader;

	public float FadeFX;

	public float _Size;

	public float _Smooth;

	public float _Dist;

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
