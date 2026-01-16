using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Fog_Smoke : MonoBehaviour
{
	public Shader SCShader;

	public bool _Visualize;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float _Distance;

	public float _Size;

	public float DistortionLevel;

	public float DistortionSize;

	public float LightIntensity;

	public bool AutoAnimatedNear;

	public float AutoAnimatedNearSpeed;

	private Texture2D Texture2;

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
