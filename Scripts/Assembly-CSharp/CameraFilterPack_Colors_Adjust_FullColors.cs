using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Colors_Adjust_FullColors : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Red_R;

	public float Red_G;

	public float Red_B;

	public float Red_Constant;

	public float Green_R;

	public float Green_G;

	public float Green_B;

	public float Green_Constant;

	public float Blue_R;

	public float Blue_G;

	public float Blue_B;

	public float Blue_Constant;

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
