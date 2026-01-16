using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Atmosphere_Rain_Pro : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Fade;

	public float Intensity;

	public float DirectionX;

	public float Size;

	public float Speed;

	public float Distortion;

	public float StormFlashOnOff;

	public float DropOnOff;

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
