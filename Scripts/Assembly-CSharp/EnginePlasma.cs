using System;
using UnityEngine;

public sealed class EnginePlasma : MonoBehaviour
{
	[Serializable]
	private sealed class LensFlareProperty : UpdateableProperty
	{
		[SerializeField]
		private LensFlare m_lensFlare;

		public override float Value
		{
			get
			{
				return 0f;
			}
			protected set
			{
			}
		}
	}

	[Serializable]
	private sealed class ParticleEmitterProperty : UpdateableProperty
	{
		[SerializeField]
		private ParticleSystem m_emitter;

		public override float Value
		{
			get
			{
				return 0f;
			}
			protected set
			{
			}
		}
	}

	private abstract class UpdateableProperty
	{
		private enum Mode
		{
			Add = 0,
			Multiply = 1
		}

		private float m_initialValue;

		[SerializeField]
		private float m_targetValue;

		[SerializeField]
		private Mode m_updateValueMode;

		public abstract float Value { get; protected set; }

		public void Initialize()
		{
		}

		public void Update(float factor)
		{
		}
	}

	[SerializeField]
	private ParticleEmitterProperty[] m_emitters;

	[SerializeField]
	private LensFlareProperty[] m_lensFlares;

	[SerializeField]
	private SpaceshipController m_spaceshipController;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
