using System.Collections;
using MalbersAnimations.Utilities;
using UnityEngine;
using UnityEngine.AI;

namespace MalbersAnimations
{
	public class AnimalAIControl : MonoBehaviour
	{
		private NavMeshAgent agent;

		protected Animal animal;

		protected Animal Target_is_Animal;

		protected ActionZone Target_is_ActionZone;

		protected MWayPoint Target_is_Waypoint;

		public Transform target;

		private Transform deltaTarget;

		public bool AutoSpeed;

		public float ToTrot;

		public float ToRun;

		public bool debug;

		private bool isInActionState;

		private bool StartingAction;

		protected float DefaultStoppingDistance;

		private bool isMoving;

		protected float RemainingDistance;

		public NavMeshAgent Agent => null;

		private void Start()
		{
		}

		protected virtual void StartAgent()
		{
		}

		private void Update()
		{
		}

		private void UpdateTarget()
		{
		}

		private void DisableAgent()
		{
		}

		private void TryActionZone()
		{
		}

		protected virtual void UpdateAgent()
		{
		}

		protected virtual void CheckOffMeshLinks()
		{
		}

		protected virtual void AutomaticSpeed()
		{
		}

		public void SetTarget(Transform target)
		{
		}

		protected virtual void Agent_Stop()
		{
		}

		protected void Agent_Resume()
		{
		}

		private IEnumerator ToogleAgent()
		{
			return null;
		}
	}
}
