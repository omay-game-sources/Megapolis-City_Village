using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Drawing_EnhancedComics : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Material SCMaterial;

	public float DotSize;

	public float _ColorR;

	public float _ColorG;

	public float _ColorB;

	public float _Blood;

	public float _SmoothStart;

	public float _SmoothEnd;

	public Color ColorRGB;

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
