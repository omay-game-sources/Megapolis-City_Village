using UnityEngine;

public sealed class ParticleFollow : MonoBehaviour
{
	private Transform m_cachedTransform;

	private ParticleSystemRenderer m_particleRenderer;

	[SerializeField]
	private Vector2 m_particleScaleRange;

	[SerializeField]
	private float m_positionSmooth;

	[SerializeField]
	private float m_rotatoionSmooth;

	[SerializeField]
	private SpaceshipController m_target;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
