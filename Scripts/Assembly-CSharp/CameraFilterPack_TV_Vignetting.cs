using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_Vignetting : MonoBehaviour
{
	public Shader SCShader;

	private Material SCMaterial;

	private Texture2D Vignette;

	public float Vignetting;

	public float VignettingFull;

	public float VignettingDirt;

	public Color VignettingColor;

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
