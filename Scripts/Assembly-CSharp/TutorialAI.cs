using UnityEngine;

public class TutorialAI : CharacterInput
{
	private CharacterMotor motor;

	public PlayerModel model;

	public Transform xform { get; set; }

	public CharacterAnimator character { get; set; }

	public bool attack { get; set; }

	public bool roll { get; set; }

	private void Awake()
	{
	}

	public void Reset()
	{
	}

	public override float GetSpeed()
	{
		return 0f;
	}

	public override bool GetAttackDown()
	{
		return false;
	}

	public override bool GetRollDown()
	{
		return false;
	}

	public override Vector3 GetMove()
	{
		return default(Vector3);
	}
}
