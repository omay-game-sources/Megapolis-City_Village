using System;
using UnityEngine;

[Serializable]
public struct ColorBlockExtended
{
	[SerializeField]
	private Color m_NormalColor;

	[SerializeField]
	private Color m_HighlightedColor;

	[SerializeField]
	private Color m_PressedColor;

	[SerializeField]
	private Color m_ActiveColor;

	[SerializeField]
	private Color m_ActiveHighlightedColor;

	[SerializeField]
	private Color m_ActivePressedColor;

	[SerializeField]
	private Color m_DisabledColor;

	[SerializeField]
	private float m_ColorMultiplier;

	[SerializeField]
	private float m_FadeDuration;

	public static ColorBlockExtended defaultColorBlock => default(ColorBlockExtended);

	public Color normalColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color highlightedColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color pressedColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color disabledColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color activeColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color activeHighlightedColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Color activePressedColor
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public float colorMultiplier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float fadeDuration
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}
}
