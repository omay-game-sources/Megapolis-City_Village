using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Matrix : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public bool _Visualize;

	public float _FixDistance;

	public float LightIntensity;

	public float MatrixSize;

	public float MatrixSpeed;

	public float Fade;

	public Color _MatrixColor;

	public static Color ChangeColorRGB;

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
