using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_AAA_SuperHexagon : MonoBehaviour
{
	public Shader SCShader;

	public float _AlphaHexa;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float HexaSize;

	public float _BorderSize;

	public Color _BorderColor;

	public Color _HexaColor;

	public float _SpotSize;

	public Vector2 center;

	public float Radius;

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
