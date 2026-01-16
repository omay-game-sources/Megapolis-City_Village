using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Rain_RainFX : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Speed;

	public float Fade;

	[HideInInspector]
	public int Count;

	private Vector4[] Coord;

	public static Color ChangeColorRGB;

	private Texture2D Texture2;

	private Texture2D Texture3;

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
