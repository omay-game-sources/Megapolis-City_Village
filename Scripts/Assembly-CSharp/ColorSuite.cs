using UnityEngine;

[ExecuteInEditMode]
[ImageEffectTransformsToLDR]
public class ColorSuite : MonoBehaviour
{
	public enum DitherMode
	{
		Off = 0,
		Ordered = 1,
		Triangular = 2
	}

	[SerializeField]
	private float _colorTemp;

	[SerializeField]
	private float _colorTint;

	[SerializeField]
	private bool _toneMapping;

	[SerializeField]
	private float _exposure;

	[SerializeField]
	private float _saturation;

	[SerializeField]
	private AnimationCurve _rCurve;

	[SerializeField]
	private AnimationCurve _gCurve;

	[SerializeField]
	private AnimationCurve _bCurve;

	[SerializeField]
	private AnimationCurve _cCurve;

	[SerializeField]
	private DitherMode _ditherMode;

	[SerializeField]
	private Shader shader;

	private Material _material;

	private Texture2D _lutTexture;

	public float colorTemp
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float colorTint
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool toneMapping
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float exposure
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float saturation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public AnimationCurve redCurve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AnimationCurve greenCurve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AnimationCurve blueCurve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AnimationCurve rgbCurve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DitherMode ditherMode
	{
		get
		{
			return default(DitherMode);
		}
		set
		{
		}
	}

	private static Color EncodeRGBM(float r, float g, float b)
	{
		return default(Color);
	}

	private static float StandardIlluminantY(float x)
	{
		return 0f;
	}

	private static Vector3 CIExyToLMS(float x, float y)
	{
		return default(Vector3);
	}

	private void Setup()
	{
	}

	private void UpdateLUT()
	{
	}

	private Vector3 CalculateColorBalance()
	{
		return default(Vector3);
	}

	private void Start()
	{
	}

	private void OnValidate()
	{
	}

	private void Reset()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
	}
}
