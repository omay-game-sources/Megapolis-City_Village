using UnityEngine;

public abstract class EnergyBarOnGUIBase : EnergyBarBase
{
	protected enum MaterialType
	{
		StandardTransparent = 0,
		StandardTransparentPre = 1,
		HorizontalFill = 2,
		HorizontalFillPre = 3,
		VerticalFill = 4,
		VerticalFillPre = 5,
		ExpandFill = 6,
		ExpandFillPre = 7,
		RadialFill = 8,
		RadialFillPre = 9
	}

	public enum ResizeMode
	{
		None = 0,
		Fixed = 1,
		Stretch = 2,
		KeepRatio = 3
	}

	protected const string ShaderStandardTransparentName = "Custom/Energy Bar Toolkit/Unlit";

	protected const string ShaderStandardTransparentPreName = "Custom/Energy Bar Toolkit/Unlit Pre";

	protected const string ShaderHorizontalFillName = "Custom/Energy Bar Toolkit/Horizontal Fill";

	protected const string ShaderHorizontalFillPreName = "Custom/Energy Bar Toolkit/Horizontal Fill Pre";

	protected const string ShaderVerticalFillName = "Custom/Energy Bar Toolkit/Vertical Fill";

	protected const string ShaderVerticalFillPreName = "Custom/Energy Bar Toolkit/Vertical Fill Pre";

	protected const string ShaderExpandFillName = "Custom/Energy Bar Toolkit/Expand Fill";

	protected const string ShaderExpandFillPreName = "Custom/Energy Bar Toolkit/Expand Fill Pre";

	protected const string ShaderRadialFillName = "Custom/Energy Bar Toolkit/Radial Fill";

	protected const string ShaderRadialFillPreName = "Custom/Energy Bar Toolkit/Radial Fill Pre";

	protected const string ShaderParamProgress = "_Progress";

	protected const string ShaderParamColor = "_Color";

	protected const string ShaderParamInvert = "_Invert";

	protected const string ShaderParamVisibleRect = "_Rect";

	public Tex[] texturesBackground;

	public Tex[] texturesForeground;

	public bool premultipliedAlpha;

	public int guiDepth;

	public GameObject anchorObject;

	public Camera anchorCamera;

	public ResizeMode resizeMode;

	public Pivot pivot;

	public bool positionSizeFromTransform;

	public bool positionSizeFromTransformNormalized;

	public bool labelOutlineEnabled;

	public Color labelOutlineColor;

	public Pivot labelPivot;

	public GUISkin labelSkin;

	private Material[] materials;

	public abstract Vector2 SizePixels { get; set; }

	public abstract Vector2 TextureSizePixels { get; }

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}

	protected void OnGUI()
	{
	}

	protected Material MaterialStandard()
	{
		return null;
	}

	protected Material MaterialHorizFill()
	{
		return null;
	}

	protected Material MaterialVertFill()
	{
		return null;
	}

	protected Material MaterialExpandFill()
	{
		return null;
	}

	protected Material MaterialRadialFill()
	{
		return null;
	}

	private void CreateMaterial()
	{
	}

	private void DestroyMaterial()
	{
	}

	protected void ShaderSetProgress(float progress, Material mat)
	{
	}

	protected void ShaderSetInvert(bool invert, Material mat)
	{
	}

	protected void ShaderSetColor(Color color, Material mat)
	{
	}

	protected void ShaderSetVisibleRect(Rect visibleRect, Material mat)
	{
	}

	protected void GUIDrawBackground()
	{
	}

	protected void GUIDrawForeground()
	{
	}

	protected void DrawTexture(Rect rect, Texture2D texture, Color tint)
	{
	}

	protected void DrawTexture(Rect rect, Texture2D texture, Rect coords, Color tint)
	{
	}

	protected void DrawTextureHorizFill(Rect rect, Texture2D texture, Rect visibleRect, Color color, bool invert, float progress)
	{
	}

	protected void DrawTextureVertFill(Rect rect, Texture2D texture, Rect visibleRect, Color color, bool invert, float progress)
	{
	}

	protected void DrawTextureExpandFill(Rect rect, Texture2D texture, Rect visibleRect, Color color, bool invert, float progress)
	{
	}

	protected void DrawTextureRadialFill(Rect rect, Texture2D texture, Color color, bool invert, float progress, float offset, float length)
	{
	}

	protected void GUIDrawLabel()
	{
	}

	private Rect ApplyLabelPivot(Rect r)
	{
		return default(Rect);
	}

	private void LabelWithOutline(Rect rect, string text, GUIStyle style, Color color, float size)
	{
	}

	protected Vector2 TransformScale()
	{
		return default(Vector2);
	}

	protected Vector2 RealPosition(Vector2 pos, Vector2 bounds)
	{
		return default(Vector2);
	}

	protected override Color ComputeColor(Color localColor)
	{
		return default(Color);
	}

	protected Vector2 GetSizePixels(Vector2 manualSize)
	{
		return default(Vector2);
	}

	protected void SetSizePixels(ref Vector2 manualSize, Vector2 value)
	{
	}

	public void ResetSize()
	{
	}

	protected override bool IsVisible()
	{
		return false;
	}
}
