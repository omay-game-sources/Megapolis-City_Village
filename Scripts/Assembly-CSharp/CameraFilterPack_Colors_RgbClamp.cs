using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Colors_RgbClamp : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Red_Start;

	public float Red_End;

	public float Green_Start;

	public float Green_End;

	public float Blue_Start;

	public float Blue_End;

	public float RGB_Start;

	public float RGB_End;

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
