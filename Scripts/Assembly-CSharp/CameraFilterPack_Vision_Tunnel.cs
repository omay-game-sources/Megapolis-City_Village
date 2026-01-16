using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Vision_Tunnel : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Value;

	public float Value2;

	public float Intensity;

	private float Value4;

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
