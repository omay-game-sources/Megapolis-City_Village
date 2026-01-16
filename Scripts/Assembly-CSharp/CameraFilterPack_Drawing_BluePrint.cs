using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Drawing_BluePrint : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public Color Pencil_Color;

	public float Pencil_Size;

	public float Pencil_Correction;

	public float Intensity;

	public float Speed_Animation;

	public float Corner_Lose;

	public float Fade_Paper_to_BackColor;

	public float Fade_With_Original;

	public Color Back_Color;

	private Material SCMaterial;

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
