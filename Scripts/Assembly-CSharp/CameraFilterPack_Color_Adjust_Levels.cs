using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Color_Adjust_Levels : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float levelMinimum;

	public float levelMiddle;

	public float levelMaximum;

	public float minOutput;

	public float maxOutput;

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
