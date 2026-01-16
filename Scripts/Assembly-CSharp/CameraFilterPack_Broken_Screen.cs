using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Broken_Screen : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Fade;

	public float Shadow;

	private Material SCMaterial;

	private Texture2D Texture2;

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
