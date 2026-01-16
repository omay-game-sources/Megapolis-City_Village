using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blend2Camera_SplitScreen3D : MonoBehaviour
{
	private string ShaderName;

	public Shader SCShader;

	public Camera Camera2;

	private float TimeX;

	private Material SCMaterial;

	public float _FixDistance;

	public float _Distance;

	public float _Size;

	public float SwitchCameraToCamera2;

	public float BlendFX;

	public float SplitX;

	public float SplitY;

	public float Smooth;

	public float Rotation;

	private bool ForceYSwap;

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
