using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations
{
	public class ActionZone : MonoBehaviour
	{
		private static Keyframe[] K;

		public Actions actionsToUse;

		public bool automatic;

		public int ID;

		public int index;

		public float AutomaticDisabled;

		public bool HeadOnly;

		public bool ActiveOnJump;

		public bool Align;

		public Transform AlingPoint;

		public float AlignTime;

		public AnimationCurve AlignCurve;

		public bool AlignPos;

		public bool AlignRot;

		public bool AlignLookAt;

		protected List<Collider> _colliders;

		protected Animal animal;

		public AnimalEvent OnEnter;

		public AnimalEvent OnExit;

		public AnimalEvent OnAction;

		public static List<ActionZone> ActionZones;

		public float stoppingDistance;

		public Transform NextTarget;

		private Collider _collider;

		[HideInInspector]
		public bool EditorShowEvents;

		[HideInInspector]
		public bool EditorAI;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private IEnumerator EnableAction()
		{
			return null;
		}

		private void OnTriggerExit(Collider other)
		{
		}

		private IEnumerator ReEnable(Animal animal)
		{
			return null;
		}

		public virtual void _DestroyActionZone(float time)
		{
		}

		private void OnActionListener()
		{
		}

		private IEnumerator CheckForCollidersOff()
		{
			return null;
		}
	}
}
