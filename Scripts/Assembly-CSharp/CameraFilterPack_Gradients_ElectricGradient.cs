using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Gradients_ElectricGradient : MonoBehaviour
{
	public Shader SCShader;

	private string ShaderName;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Switch;

	public float Fade;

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
