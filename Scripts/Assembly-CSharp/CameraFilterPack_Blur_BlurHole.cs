using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blur_BlurHole : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Size;

	public float _Radius;

	public float _SpotSize;

	public float _CenterX;

	public float _CenterY;

	public float _AlphaBlur;

	public float _AlphaBlurInside;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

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
