using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Real_VHS : MonoBehaviour
{
	public Shader SCShader;

	private Material SCMaterial;

	private Texture2D VHS;

	private Texture2D VHS2;

	public float TRACKING;

	public float JITTER;

	public float GLITCH;

	public float NOISE;

	public float Brightness;

	public float Constrast;

	private Material material => null;

	private void Start()
	{
	}

	public static Texture2D GetRTPixels(Texture2D t, RenderTexture rt, int sx, int sy)
	{
		return null;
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
