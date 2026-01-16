using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Glasses_On_4 : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Fade;

	public float VisionBlur;

	public Color GlassesColor;

	public Color GlassesColor2;

	public float GlassDistortion;

	public float GlassAberration;

	public float UseFinalGlassColor;

	public float UseScanLine;

	public float UseScanLineSize;

	public Color GlassColor;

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
