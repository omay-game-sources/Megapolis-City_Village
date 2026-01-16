using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_AAA_SuperComputer : MonoBehaviour
{
	public Shader SCShader;

	public float _AlphaHexa;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float ShapeFormula;

	public float Shape;

	public float _BorderSize;

	public Color _BorderColor;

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
