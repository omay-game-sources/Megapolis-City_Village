using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Shield : MonoBehaviour
{
	public Shader SCShader;

	public bool _Visualize;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float _Distance;

	public float _Size;

	public float _FadeShield;

	public float LightIntensity;

	public bool AutoAnimatedNear;

	public float AutoAnimatedNearSpeed;

	public float Speed;

	public float Speed_X;

	public float Speed_Y;

	public float Intensity;

	public static Color ChangeColorRGB;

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
