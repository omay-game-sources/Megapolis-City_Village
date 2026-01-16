using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Lut_TestMode : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public Texture2D LutTexture;

	private Texture3D converted3DLut;

	public float Blend;

	public float OriginalIntensity;

	public float ResultIntensity;

	public float FinalIntensity;

	public float TestMode;

	private string MemoPath;

	private Material material => null;

	private void Start()
	{
	}

	public void SetIdentityLut()
	{
	}

	public bool ValidDimensions(Texture2D tex2d)
	{
		return false;
	}

	public void Convert(Texture2D temp2DTex)
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private void OnValidate()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}
}
