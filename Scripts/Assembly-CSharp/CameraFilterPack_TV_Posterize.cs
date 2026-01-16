using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_Posterize : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Posterize;

	public float Fade;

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
