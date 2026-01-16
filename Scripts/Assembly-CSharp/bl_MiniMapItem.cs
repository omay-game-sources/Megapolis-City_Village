using UnityEngine;
using UnityEngine.UI;

public class bl_MiniMapItem : MonoBehaviour
{
	[Separator]
	public GameObject GraphicPrefab;

	public Transform Target;

	public Vector3 OffSet;

	[Separator]
	public Sprite Icon;

	public Sprite DeathIcon;

	public Color IconColor;

	public float Size;

	[Separator]
	public bool ShowCircleArea;

	public float CircleAreaRadius;

	public Color CircleAreaColor;

	[Separator]
	[CustomToggle]
	public bool isInteractable;

	[TextArea]
	public string InfoItem;

	[Separator]
	[CustomToggle]
	public bool OffScreen;

	public float BorderOffScreen;

	public float OffScreenSize;

	public float RenderDelay;

	public ItemEffect m_Effect;

	private Image Graphic;

	private RectTransform RectRoot;

	private GameObject cacheItem;

	private RectTransform CircleAreaRect;

	private Vector3 position;

	private bl_MiniMap MiniMap;

	private bl_MiniMap _minimap;

	public Vector3 TargetPosition => default(Vector3);

	private bl_MiniMap m_miniMap => null;

	private void Start()
	{
	}

	private void CreateIcon()
	{
	}

	private void Update()
	{
	}

	private void StartEffect()
	{
	}

	public void DestroyItem(bool inmediate)
	{
	}

	public void SetIcon(Sprite ico)
	{
	}

	public void SetCircleArea(float radius, Color AreaColor)
	{
	}

	public void HideCircleArea()
	{
	}

	public void HideItem()
	{
	}

	public void ShowItem()
	{
	}
}
