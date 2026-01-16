using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blur_Tilt_Shift_V : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Amount;

	public int FastFilter;

	public float Smooth;

	public float Size;

	public float Position;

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
