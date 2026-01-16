using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blend2Camera_BlueScreen : MonoBehaviour
{
	private string ShaderName;

	public Shader SCShader;

	public Camera Camera2;

	private float TimeX;

	private Material SCMaterial;

	public float BlendFX;

	public float Adjust;

	public float Precision;

	public float Luminosity;

	public float Change_Red;

	public float Change_Green;

	public float Change_Blue;

	private RenderTexture Camera2tex;

	private Vector2 ScreenSize;

	private Material material => null;

	private void OnValidate()
	{
	}

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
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
