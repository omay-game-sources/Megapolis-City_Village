using System;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadAnimation : MonoBehaviour
	{
		[Serializable]
		public class Action
		{
			[Serializable]
			public class Tint
			{
				public bool useBase;

				public Color color;
			}

			public bool enabled;

			public MadiTween.EaseType easeType;

			public Vector3 move;

			public Vector3 rotate;

			public Vector3 scale;

			public float time;

			public bool tintEnabled;

			public Tint tint;

			public AudioClip playSound;

			public float playSoundVolume;
		}

		public Action onMouseEnter;

		public Action onMouseExit;

		public Action onTouchEnter;

		public Action onTouchExit;

		public Action onFocus;

		public Action onFocusLost;

		private MadSprite sprite;

		private Vector3 origPosition;

		private Vector3 origRotation;

		private Vector3 origScale;

		private Color origTint;

		private bool hasOrigs;

		private void Start()
		{
		}

		private void AnimOnMouseEnter()
		{
		}

		private void AnimOnMouseExit()
		{
		}

		private void AnimOnTouchEnter()
		{
		}

		private void AnimOnTouchExit()
		{
		}

		private void PlayOnFocus()
		{
		}

		private void PlayOnFocusLost()
		{
		}

		private void UpdateOrigs()
		{
		}

		private void PlayAction(Action action)
		{
		}
	}
}
