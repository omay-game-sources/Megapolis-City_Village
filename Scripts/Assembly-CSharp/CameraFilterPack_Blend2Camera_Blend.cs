using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blend2Camera_Blend : MonoBehaviour
{
	private string ShaderName;

	public Shader SCShader;

	public Camera Camera2;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float BlendFX;

	private RenderTexture Camera2tex;

	private Material material => null;

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private void OnValidate()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
