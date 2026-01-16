using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class bl_IconItem : MonoBehaviour
{
	[Separator]
	public float DestroyIn;

	[Separator]
	[SerializeField]
	private Image TargetGrapihc;

	[SerializeField]
	private RectTransform CircleAreaRect;

	public Sprite DeathIcon;

	[SerializeField]
	private Text InfoText;

	private CanvasGroup m_CanvasGroup;

	private Animator Anim;

	private float delay;

	private bl_MaskHelper MaskHelper;

	private bool open;

	private void Awake()
	{
	}

	public void DestroyIcon(bool inmediate)
	{
	}

	public void DestroyIcon(bool inmediate, Sprite death)
	{
	}

	public void GetInfoItem(string info)
	{
	}

	public void SetIcon(Sprite ico)
	{
	}

	public RectTransform SetCircleArea(float radius, Color AreaColor)
	{
		return null;
	}

	public void HideCircleArea()
	{
	}

	private IEnumerator FadeIcon()
	{
		return null;
	}

	public void InfoItem()
	{
	}

	public void DelayStart(float v)
	{
	}
}
