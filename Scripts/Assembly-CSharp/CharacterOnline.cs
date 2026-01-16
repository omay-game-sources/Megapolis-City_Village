using Photon;
using UnityEngine;

public class CharacterOnline : PunBehaviour
{
	private Transform xform;

	private CharacterAnimator character;

	private CharacterInput input;

	private CharacterMotor motor;

	public bool isBot;

	public GameObject direction;

	public Vector3 m_LastPosition { get; set; }

	public float m_AnimatorSpeed { get; set; }

	public bool firstState { get; set; }

	private void Awake()
	{
	}

	private new void OnPhotonInstantiate(PhotonMessageInfo message)
	{
	}

	private void Update()
	{
	}
}
