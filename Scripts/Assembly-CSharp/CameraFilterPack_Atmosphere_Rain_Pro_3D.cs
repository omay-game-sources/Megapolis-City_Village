using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Atmosphere_Rain_Pro_3D : MonoBehaviour
{
	public Shader SCShader;

	public bool _Visualize;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float Fade;

	public float Intensity;

	public bool DirectionFollowCameraZ;

	public float DirectionX;

	public float Size;

	public float Speed;

	public float Distortion;

	public float StormFlashOnOff;

	public float DropOnOff;

	public float Drop_Near;

	public float Drop_Far;

	public float Drop_With_Obj;

	public float Myst;

	public float Drop_Floor_Fluid;

	public Color Myst_Color;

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
