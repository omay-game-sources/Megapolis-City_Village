using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MalbersAnimations
{
	public class DragonEgg : MonoBehaviour
	{
		public enum HatchType
		{
			None = 0,
			Input = 1,
			Time = 2,
			Click = 3
		}

		protected Animator anim;

		protected Animal animal;

		public Vector3 preHatchOffset;

		public GameObject Dragon;

		public float removeShells;

		private bool crack_egg;

		[HideInInspector]
		public InputRow input;

		[HideInInspector]
		public float seconds;

		public HatchType hatchtype;

		public UnityEvent OnEggCrack;

		[HideInInspector]
		public bool ShowEvents;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private IEnumerator TimeCrackEgg()
		{
			return null;
		}

		public void CrackEgg()
		{
		}

		private IEnumerator EggDisapear(float seconds)
		{
			return null;
		}

		private void OnMouseDown()
		{
		}
	}
}
