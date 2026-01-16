using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Scan_Scene : MonoBehaviour
{
	public Shader SCShader;

	public bool _Visualize;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float _Distance;

	public float _Size;

	public bool AutoAnimatedNear;

	public float AutoAnimatedNearSpeed;

	public Color ScanColor;

	public float Fade;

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
