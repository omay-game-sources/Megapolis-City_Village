using UnityEngine;

[ExecuteInEditMode]
public class BlurBehind : MonoBehaviour
{
	public enum Mode
	{
		Absolute = 0,
		Relative = 1
	}

	public enum Settings
	{
		Standard = 0,
		Smooth = 1,
		Manual = 2
	}

	private static RenderTexture storedTexture;

	private static int count;

	private static Rect storedRect;

	public Shader blurShader;

	private Material blurMaterial;

	public Mode mode;

	public float radius;

	public Settings settings;

	public float downsample;

	public int iterations;

	public Rect cropRect;

	public Rect pixelOffset;

	public static void SetViewport()
	{
	}

	public static void ResetViewport()
	{
	}

	private void CheckSettings(int sourceSize)
	{
	}

	private void CheckOutput(int rtW, int rtH, RenderTextureFormat format)
	{
	}

	private bool CheckResources()
	{
		return false;
	}

	private bool CheckSupport()
	{
		return false;
	}

	private void CreateOutput(int width, int height, RenderTextureFormat format)
	{
	}

	private RenderTexture CropSource(RenderTexture source)
	{
		return null;
	}

	private void Downsample(RenderTexture source, RenderTexture dest)
	{
	}

	private void OnDisable()
	{
	}

	private void OnEnable()
	{
	}

	private void OnPreRender()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
	}

	private void SetOutputSize(RenderTexture source, RenderTexture croppedSource, out int width, out int height)
	{
		width = default(int);
		height = default(int);
	}
}
