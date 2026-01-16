using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Vision_SniperScore : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Fade;

	public float Size;

	public float Smooth;

	public float _Cible;

	public float _Distortion;

	public float _ExtraColor;

	public float _ExtraLight;

	public Color _Tint;

	private float StretchX;

	private float StretchY;

	public float _PosX;

	public float _PosY;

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
