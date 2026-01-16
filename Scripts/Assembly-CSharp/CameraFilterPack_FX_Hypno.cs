using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_FX_Hypno : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Speed;

	public float Red;

	public float Green;

	public float Blue;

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
