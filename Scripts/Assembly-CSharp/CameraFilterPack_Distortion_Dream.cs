using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Distortion_Dream : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Distortion;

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
