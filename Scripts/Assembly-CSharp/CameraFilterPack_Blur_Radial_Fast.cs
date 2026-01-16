using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blur_Radial_Fast : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Intensity;

	public float MovX;

	public float MovY;

	private float blurWidth;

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
