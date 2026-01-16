using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class bl_MiniMap : MonoBehaviour
{
	[Serializable]
	public enum RenderType
	{
		RealTime = 0,
		Picture = 1
	}

	[Serializable]
	public enum RenderMode
	{
		Mode2D = 0,
		Mode3D = 1
	}

	[Serializable]
	public enum MapType
	{
		Target = 0,
		World = 1
	}

	[Separator]
	public GameObject m_Target;

	public string LevelName;

	[LayerMask]
	public int MiniMapLayer;

	public KeyCode ToogleKey;

	public Camera MMCamera;

	public RenderType m_Type;

	public RenderMode m_Mode;

	public MapType m_MapType;

	[Separator]
	public float IconMultiplier;

	public int scrollSensitivity;

	public float DefaultHeight;

	public float maxHeight;

	public float minHeight;

	public KeyCode IncreaseHeightKey;

	public KeyCode DecreaseHeightKey;

	public float LerpHeight;

	[Separator]
	[CustomToggle]
	public bool useCompassRotation;

	public float CompassSize;

	[CustomToggle]
	public bool RotationAlwaysFront;

	[CustomToggle]
	public bool DynamicRotation;

	[CustomToggle]
	public bool SmoothRotation;

	public float LerpRotation;

	[Separator]
	[CustomToggle]
	public bool ShowLevelName;

	[CustomToggle]
	public bool ShowPanelInfo;

	public float HitEffectSpeed;

	[SerializeField]
	private Animator BottonAnimator;

	[SerializeField]
	private Animator PanelInfoAnimator;

	[SerializeField]
	private Animator HitEffectAnimator;

	[Separator]
	public Vector3 FullMapPosition;

	public Vector3 FullMapRotation;

	public Vector2 FullMapSize;

	private Vector3 MiniMapPosition;

	private Vector3 MiniMapRotation;

	private Vector2 MiniMapSize;

	[Space]
	public float LerpTransition;

	[Space]
	public string GetWorldRect;

	[Separator]
	[CustomToggle]
	public bool CanDragMiniMap;

	[CustomToggle]
	public bool DragOnlyOnFullScreen;

	[CustomToggle]
	public bool ResetOffSetOnChange;

	public Vector2 DragMovementSpeed;

	public Vector2 MaxOffSetPosition;

	public Texture2D DragCursorIcon;

	public Vector2 HotSpot;

	[Separator]
	public Texture MapTexture;

	public Color TintColor;

	public Color SpecularColor;

	public Color EmessiveColor;

	public float EmissionAmount;

	[SerializeField]
	private Material ReferenceMat;

	[Space]
	public GameObject MapPlane;

	public RectTransform WorldSpace;

	[Separator]
	public Canvas m_Canvas;

	public RectTransform MMUIRoot;

	public Image PlayerIcon;

	[SerializeField]
	private GameObject ItemPrefabSimple;

	[SerializeField]
	private GameObject ItemPrefab;

	public Dictionary<string, Transform> ItemsList;

	public static bool isFullScreen;

	public static Camera MiniMapCamera;

	public static RectTransform MapUIRoot;

	private Vector3 DragOffset;

	private bool DefaultRotationMode;

	private Vector3 DeafultMapRot;

	private bool DefaultRotationCircle;

	private GameObject plane;

	private float defaultYCameraPosition;

	private const string MMHeightKey = "MinimapCameraHeight";

	private bool getDelayPositionCamera;

	private Transform t;

	private bl_MaskHelper _maskHelper;

	public Transform Target => null;

	public Vector3 TargetPosition => default(Vector3);

	private Transform m_Transform => null;

	private bl_MaskHelper m_maskHelper => null;

	private void Awake()
	{
	}

	private void CreateMapPlane()
	{
	}

	private void DelayPositionInvoke()
	{
	}

	public void ConfigureCamera3D()
	{
	}

	public void ConfigureWorlTarget()
	{
	}

	private void Update()
	{
	}

	private void PositionControll()
	{
	}

	private void RotationControll()
	{
	}

	private void Inputs()
	{
	}

	private void MapSize()
	{
	}

	private void ToggleSize()
	{
	}

	public void SetDragPosition(Vector3 pos)
	{
	}

	public void GoToTarget()
	{
	}

	private IEnumerator ResetOffset()
	{
		return null;
	}

	public void ChangeHeight(bool b)
	{
	}

	public void DoHitEffect()
	{
	}

	public Material CreateMaterial()
	{
		return null;
	}

	public void CreateNewItem(bl_MMItemInfo item)
	{
	}

	private void ResetMapRotation()
	{
	}

	public void RotationMap(bool mode)
	{
	}

	public void ChangeMapSize(bool fullscreen)
	{
	}

	public void SetTarget(GameObject t)
	{
	}

	public void SetMapTexture(Texture t)
	{
	}

	private void GetMiniMapSize()
	{
	}

	private void GetFullMapSize()
	{
	}
}
