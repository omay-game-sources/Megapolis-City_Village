using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadSprite : MadNode
	{
		private class Quad
		{
			public enum Point
			{
				TopLeft = 0,
				TopRight = 1,
				BottomRight = 2,
				BottomLeft = 3
			}

			public Point anchor;

			public float offset;

			public float progress;

			public bool invert;

			public Quad(bool invert)
			{
			}

			public Quad(Quad other)
			{
			}

			public Vector2[] Points(float left, float top, float right, float bottom)
			{
				return null;
			}

			private float Y(float val)
			{
				return 0f;
			}
		}

		public enum InputType
		{
			SingleTexture = 0,
			TextureAtlas = 1
		}

		public enum PivotPoint
		{
			BottomLeft = 0,
			TopLeft = 1,
			TopRight = 2,
			BottomRight = 3,
			Left = 4,
			Top = 5,
			Right = 6,
			Bottom = 7,
			Center = 8,
			Custom = 9
		}

		public enum FillType
		{
			None = 0,
			LeftToRight = 1,
			RightToLeft = 2,
			BottomToTop = 3,
			TopToBottom = 4,
			ExpandHorizontal = 5,
			ExpandVertical = 6,
			RadialCW = 7,
			RadialCCW = 8
		}

		public enum EventFlags
		{
			None = 0,
			MouseHover = 1,
			MouseClick = 2,
			Touch = 4,
			Focus = 8,
			All = 15
		}

		public delegate void Action(MadSprite sprite);

		public delegate void SetupShader(Material material);

		public MadPanel panel;

		private MadPanel cachedPanel;

		public bool visible;

		public bool editorSelectable;

		public PivotPoint pivotPoint;

		public Vector2 customPivotPoint;

		public Color tint;

		public InputType inputType;

		public Texture2D texture;

		public Texture2D lastTexture;

		public MadAtlas textureAtlas;

		public string textureAtlasSpriteGUID;

		public string lastTextureAtlasSpriteGUID;

		public Vector2 textureOffset;

		public Vector2 textureRepeat;

		public bool hasPremultipliedAlpha;

		public int guiDepth;

		public EventFlags eventFlags;

		protected float left;

		protected float top;

		protected float right;

		protected float bottom;

		public float liveLeft;

		public float liveBottom;

		public float liveRight;

		public float liveTop;

		public bool hasLiveBounds;

		private bool triedToGetLiveBounds;

		public FillType fillType;

		public float fillValue;

		public float radialFillOffset;

		public float radialFillLength;

		private bool actionsInitialized;

		private string shaderName;

		private SetupShader setupShaderFunction;

		private int materialVariation;

		private Vector2 _initialSize;

		private bool _hasFocus;

		private Action _onMouseEnter;

		private Action _onMouseExit;

		private Action _onTouchEnter;

		private Action _onTouchExit;

		private Action _onMouseDown;

		private Action _onMouseUp;

		private Action _onTap;

		private Action _onFocus;

		private Action _onFocusLost;

		public Texture2D currentTexture => null;

		public int currentTextureWidth => 0;

		public int currentTextureHeight => 0;

		public Vector2 initialSize
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 size
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public bool hasFocus
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Action onMouseEnter
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onMouseExit
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onTouchEnter
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onTouchExit
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onMouseDown
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onMouseUp
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onTap
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onFocus
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Action onFocusLost
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void NullAction(MadSprite s)
		{
		}

		public virtual Rect GetBounds()
		{
			return default(Rect);
		}

		public virtual Rect GetTransformedBounds()
		{
			return default(Rect);
		}

		private Rect GetLiveBounds()
		{
			return default(Rect);
		}

		public void GetWorldCorners(ref Vector3[] arr)
		{
		}

		protected virtual void OnEnable()
		{
		}

		public void TryFocus()
		{
		}

		private void OnDisable()
		{
		}

		protected virtual void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void RegisterSpriteIfNeeded()
		{
		}

		private void RegisterSprite()
		{
		}

		private void UnregisterSprite(MadPanel panel)
		{
		}

		protected virtual void Update()
		{
		}

		private void UpdateRenderMode()
		{
		}

		private void UpdateTexture()
		{
		}

		private bool NeedLiveBounds()
		{
			return false;
		}

		public void SetMaterial(string shader, SetupShader setupShader)
		{
		}

		private void InitActions()
		{
		}

		public virtual bool CanDraw()
		{
			return false;
		}

		public virtual Material GetMaterial()
		{
			return null;
		}

		public virtual void DrawOn(ref MadList<Vector3> vertices, ref MadList<Color32> colors, ref MadList<Vector2> uv, ref MadList<int> triangles, out Material material)
		{
			material = null;
		}

		public void DrawOnRegular(ref MadList<Vector3> vertices, ref MadList<Color32> colors, ref MadList<Vector2> uv, ref MadList<int> triangles)
		{
		}

		public void DrawOnQuad(ref MadList<Vector3> vertices, ref MadList<Color32> colors, ref MadList<Vector2> uv, ref MadList<int> triangles)
		{
		}

		private float LiveCoordX(float pos)
		{
			return 0f;
		}

		private float LiveCoordY(float pos)
		{
			return 0f;
		}

		private Vector2 FixUV(Vector2 uv)
		{
			return default(Vector2);
		}

		protected Matrix4x4 TransformMatrix()
		{
			return default(Matrix4x4);
		}

		protected void UpdatePivotPoint()
		{
		}

		protected Vector3 PivotPointTranslate(Vector3 p, Rect bounds)
		{
			return default(Vector3);
		}

		public void ResizeToTexture()
		{
		}

		public void MinMaxDepthRecursively(out int min, out int max)
		{
			min = default(int);
			max = default(int);
		}

		public void RecalculateLiveBounds()
		{
		}

		private bool IsOpaque(Color32 color)
		{
			return false;
		}

		public void AnimScale(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimScaleTo(Vector3 scale, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimMove(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimMoveTo(Vector3 target, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimRotate(Vector3 from, Vector3 to, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimRotateTo(Vector3 rotation, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimColor(Color from, Color to, float time, MadiTween.EaseType easing)
		{
		}

		public void AnimColorTo(Color color, float time, MadiTween.EaseType easing)
		{
		}

		public void OnTintChange(Color color)
		{
		}
	}
}
