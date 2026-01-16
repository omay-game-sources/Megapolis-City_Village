using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_ARCADE_2 : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Interferance_Size;

	public float Interferance_Speed;

	public float Contrast;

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
