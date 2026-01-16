using UnityEngine;

[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
public class WFX_DistortionAndBloom : MonoBehaviour
{
	public float RenderTextureResolutoinFactor;

	public bool UseBloom;

	public float Threshold;

	[SerializeField]
	public float SoftKnee;

	public float Radius;

	public float Intensity;

	public bool HighQuality;

	public bool AntiFlicker;

	private const string shaderName = "Hidden/KriptoFX/PostEffects/WFX_Bloom";

	private const string shaderAdditiveName = "Hidden/KriptoFX/PostEffects/WFX_BloomAdditive";

	private RenderTexture source;

	private RenderTexture destination;

	private int previuosFrameWidth;

	private int previuosFrameHeight;

	private float previousScale;

	private Camera _cameraInstance;

	private Material m_Material;

	private Material m_MaterialAdditive;

	private const int kMaxIterations = 16;

	private readonly RenderTexture[] m_blurBuffer1;

	private readonly RenderTexture[] m_blurBuffer2;

	public Material mat => null;

	public Material matAdditive => null;

	public static Material CheckShaderAndCreateMaterial(Shader s)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnGUI()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private void InitializeRenderTarget()
	{
	}

	private void UpdateBloom()
	{
	}

	private void InitializeCameraCopy()
	{
	}

	private void UpdateCameraCopy()
	{
	}
}
