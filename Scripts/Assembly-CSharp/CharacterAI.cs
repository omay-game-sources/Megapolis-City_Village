using UnityEngine;

public class CharacterAI : CharacterInput
{
	private Transform xform;

	private Transform camT;

	private CharacterMotor motor;

	private CharacterAnimator character;

	private bool sword;

	private bool shoot;

	private bool roll;

	private Transform attackTarget;

	private Transform itemTarget;

	private Transform energyTarget;

	private bool randomMove;

	private bool isSlow;

	public int iq;

	private int chasePlayerTime;

	private Transform center;

	private DragonController boss;

	private bool attackBoss;

	private bool inRoll;

	public bool offensive { get; set; }

	public bool moving { get; set; }

	public bool runToCenter { get; set; }

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Resume()
	{
	}

	private void StopRunToCenter()
	{
	}

	private void Think()
	{
	}

	private void AttackingMove()
	{
	}

	private void Update()
	{
	}

	private void ThinkBoss()
	{
	}

	private bool CanPick(GameObject go)
	{
		return false;
	}

	private void SlowMove()
	{
	}

	private void AttackingMove2()
	{
	}

	private void DefendingMove()
	{
	}

	public void Evade()
	{
	}

	public void NoItem()
	{
	}

	public void RollStart()
	{
	}

	public void RollEnd()
	{
	}

	public override float GetSpeed()
	{
		return 0f;
	}

	public override bool GetSwordDown()
	{
		return false;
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
