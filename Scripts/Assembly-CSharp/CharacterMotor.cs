using UnityEngine;

public class CharacterMotor : MonoBehaviour
{
	private Transform xform;

	private CharacterController controller;

	private Vector3 move;

	private CharacterAnimator character;

	private CharacterInput input;

	public float speed;

	public float rollSpeed;

	public float rotationDamping;

	public float rollRate;

	public float rollDuration;

	private float rollRateTime;

	private float rollDurationTime;

	private CharacterAI ai;

	private bool canChangeCam;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public bool IsRolling()
	{
		return false;
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}
}
