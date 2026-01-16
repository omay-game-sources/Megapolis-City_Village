using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_CompressionFX : MonoBehaviour
{
	public Shader SCShader;

	private Vector4 ScreenResolution;

	private float TimeX;

	public float Parasite;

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
