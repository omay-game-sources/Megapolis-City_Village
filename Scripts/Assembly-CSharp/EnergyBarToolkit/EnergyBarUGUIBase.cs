using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnergyBarToolkit
{
	public abstract class EnergyBarUGUIBase : EnergyBarBase
	{
		[Serializable]
		public class SpriteTex : AbstractTex
		{
			public Sprite sprite;

			public Material material;

			public SpriteTex()
			{
			}

			public SpriteTex(Sprite sprite)
			{
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		[Serializable]
		public class SpriteBind
		{
			public Image image;

			public int index;

			public SpriteBind(Image image, int index)
			{
			}
		}

		public List<SpriteTex> spritesBackground;

		public List<SpriteTex> spritesForeground;

		public Text label;

		public SpriteTex effectBurnSprite;

		public bool debugMode;

		[SerializeField]
		protected List<GameObject> createdChildren;

		[SerializeField]
		protected List<SpriteBind> backgroundBinds;

		[SerializeField]
		protected List<SpriteBind> foregroundBinds;

		protected RectTransform rectTransform;

		public override Rect DrawAreaRect => default(Rect);

		public abstract void SetNativeSize();

		protected override void OnEnable()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateBackgroundForegroundColor()
		{
		}

		private void UpdateColor(List<SpriteBind> binds, List<SpriteTex> sprites)
		{
		}

		private void UpdateLabel()
		{
		}

		protected void BuildBackgroundImages()
		{
		}

		protected void BuildForegroundImages()
		{
		}

		private void BuildImagesFromList(List<SpriteTex> sprites, string prefix, ref List<SpriteBind> store)
		{
		}

		protected virtual Image.Type GetImageType()
		{
			return default(Image.Type);
		}

		protected T CreateChild<T>(string childName) where T : Component
		{
			return null;
		}

		protected T CreateChild<T>(string childName, Transform parent) where T : Component
		{
			return null;
		}

		private void SetAsLastGenerated(Transform child)
		{
		}

		private int NonGeneratedLowestIndex()
		{
			return 0;
		}

		private bool IsGenerated(Transform child)
		{
			return false;
		}

		protected void RemoveCreatedChildren()
		{
		}

		protected void SetSize(RectTransform rt, float w, float h)
		{
		}

		protected void SetSize(RectTransform rt, Vector2 size)
		{
		}

		protected override bool IsVisible()
		{
			return false;
		}

		protected void MoveLabelToTop()
		{
		}

		private void UpdateDebugMode(bool value)
		{
		}

		private void ApplyDebugMode(GameObject gameObject, bool enabled)
		{
		}
	}
}
