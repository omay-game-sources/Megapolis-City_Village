using UnityEngine;
using UnityEngine.AI;

public class CharacterInput : MonoBehaviour
{
	public NavMeshAgent agent { get; set; }

	public virtual bool GetSwordDown()
	{
		return false;
	}

	public virtual bool GetAttackDown()
	{
		return false;
	}

	public virtual bool GetRollDown()
	{
		return false;
	}

	public virtual Vector3 GetMove()
	{
		return default(Vector3);
	}

	public virtual float GetForward()
	{
		return 0f;
	}

	public virtual float GetSpeed()
	{
		return 0f;
	}
}
