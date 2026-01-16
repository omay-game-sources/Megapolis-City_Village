using System;
using UnityEngine;
using UnityEngine.Events;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class Effect
	{
		public string Name;

		public int ID;

		public bool active;

		public Transform root;

		public bool isChild;

		public bool useRootRotation;

		public GameObject effect;

		public Vector3 RotationOffset;

		public Vector3 PositionOffset;

		public Vector3 ScaleMultiplier;

		public float life;

		public float delay;

		public bool instantiate;

		public bool toggleable;

		public bool On;

		public EffectModifier Modifier;

		public UnityEvent OnPlay;

		public UnityEvent OnStop;

		protected Transform owner;

		protected GameObject instance;

		public Transform Owner
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject Instance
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
}
