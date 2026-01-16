using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations
{
	public class MalbersInput : MonoBehaviour
	{
		private iMalbersInputs character;

		private Vector3 m_CamForward;

		private Vector3 m_Move;

		private Transform m_Cam;

		public List<InputRow> inputs;

		public bool ActiveHorizontal;

		public bool ActiveVertical;

		public string Horizontal;

		public string Vertical;

		public bool cameraBaseInput;

		public bool alwaysForward;

		private float h;

		private float v;

		protected InputRow Attack1;

		protected InputRow Attack2;

		protected InputRow Action;

		protected InputRow Jump;

		protected InputRow Shift;

		protected InputRow Fly;

		protected InputRow Down;

		protected InputRow Dodge;

		protected InputRow Death;

		protected InputRow Stun;

		protected InputRow Damaged;

		protected InputRow Speed1;

		protected InputRow Speed2;

		protected InputRow Speed3;

		public bool CameraBaseInput
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void FindAllInputs()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public virtual Vector3 CameraInputBased()
		{
			return default(Vector3);
		}

		protected virtual void SetInput()
		{
		}

		public virtual void EnableInput(string inputName, bool value)
		{
		}

		protected bool GetInput(string name)
		{
			return false;
		}

		public virtual bool IsActive(string name)
		{
			return false;
		}

		public virtual InputRow FindInput(string name)
		{
			return null;
		}
	}
}
