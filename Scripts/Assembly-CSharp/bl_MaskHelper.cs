using UnityEngine;
using UnityEngine.UI;

public class bl_MaskHelper : MonoBehaviour
{
	public Sprite MiniMapMask;

	public Sprite WorldMapMask;

	[SerializeField]
	private Image Background;

	[SerializeField]
	private Sprite MiniMapBackGround;

	[SerializeField]
	private Sprite WorldMapBackGround;

	[SerializeField]
	private RectTransform MaskIconRoot;

	private Image _image;

	private Image m_image => null;

	private void Start()
	{
	}

	public void OnChange(bool full = false)
	{
	}

	public void SetMaskedIcon(RectTransform trans)
	{
	}
}
