using UnityEngine;

public class CharacterOwnerInput : CharacterInput
{
	private Transform xform;

	private Transform camT;

	private CharacterController controller;

	private float f;

	private void Awake()
	{
	}

	public override bool GetAttackDown()
	{
		return false;
	}

	public override bool GetRollDown()
	{
		return false;
	}

	public override bool GetSwordDown()
	{
		return false;
	}

	public override Vector3 GetMove()
	{
		return default(Vector3);
	}

	public override float GetForward()
	{
		return 0f;
	}

	public override float GetSpeed()
	{
		return 0f;
	}
}
