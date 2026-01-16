using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Pixel_Pixelisation : MonoBehaviour
{
	public Shader SCShader;

	public float _Pixelisation;

	public float _SizeX;

	public float _SizeY;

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
