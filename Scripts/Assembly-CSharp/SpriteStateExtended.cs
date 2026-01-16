using System;
using UnityEngine;

[Serializable]
public struct SpriteStateExtended
{
	[SerializeField]
	private Sprite m_HighlightedSprite;

	[SerializeField]
	private Sprite m_PressedSprite;

	[SerializeField]
	private Sprite m_ActiveSprite;

	[SerializeField]
	private Sprite m_ActiveHighlightedSprite;

	[SerializeField]
	private Sprite m_ActivePressedSprite;

	[SerializeField]
	private Sprite m_DisabledSprite;

	public Sprite highlightedSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Sprite pressedSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Sprite activeSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Sprite activeHighlightedSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Sprite activePressedSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Sprite disabledSprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
