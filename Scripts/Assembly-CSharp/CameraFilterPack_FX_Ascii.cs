using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_FX_Ascii : MonoBehaviour
{
	public Shader SCShader;

	public float Value;

	public float Fade;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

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
