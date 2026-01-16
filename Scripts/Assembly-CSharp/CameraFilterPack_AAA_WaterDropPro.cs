using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_AAA_WaterDropPro : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Distortion;

	public float SizeX;

	public float SizeY;

	public float Speed;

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
