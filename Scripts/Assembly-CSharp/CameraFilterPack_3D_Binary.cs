using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Binary : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public bool _Visualize;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float LightIntensity;

	public float MatrixSize;

	public float MatrixSpeed;

	public float Fade;

	public float FadeFromBinary;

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
