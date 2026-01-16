using System;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class SimpleEvent : MonoBehaviour
	{
		[Serializable]
		public class Action
		{
			public enum Type
			{
				IncreaseByValue = 0,
				IncreaseByPercent = 1,
				DecreaseByValue = 2,
				DecreaseByPercent = 3,
				SetToValue = 4,
				SetToPercent = 5
			}

			internal SimpleEvent simpleEvent;

			public bool changeBar;

			public Type changeBarType;

			public float changeBarValue;

			public bool intervaled;

			public float timeInterval;

			private float timeIntervalAccum;

			public bool sendMessage;

			public Signal[] signals;

			public void Invoke(GameObject collider)
			{
			}

			private void InvokeActual(GameObject collider)
			{
			}

			public void Reset()
			{
			}
		}

		[Serializable]
		public class Signal
		{
			public enum ReceiverType
			{
				Self = 0,
				Collider = 1,
				FixedGameObject = 2
			}

			public enum MessageArgument
			{
				Caller = 0,
				BarValue = 1,
				BarValuePercent = 2
			}

			public ReceiverType receiverType;

			public GameObject receiver;

			public string methodName;

			public MessageArgument argument;

			public void Invoke(SimpleEvent simpleEvent, GameObject collider)
			{
			}
		}

		public enum Target
		{
			GameObjects = 0,
			Tags = 1
		}

		private enum TriggerType
		{
			Enter = 0,
			Stay = 1,
			Leave = 2
		}

		public EnergyBar energyBar;

		public Target targetType;

		public GameObject[] targetGameObjects;

		public string[] targetTags;

		public Action onTriggerEnterAction;

		public Action onTriggerStayAction;

		public Action onTriggerLeaveAction;

		private void OnEnable()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerStay(Collider other)
		{
		}

		private void OnTriggerLeave(Collider other)
		{
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
		}

		private void OnTriggerStay2D(Collider2D other)
		{
		}

		private void OnTriggerLeave2D(Collider2D other)
		{
		}

		private void OnTrigger(GameObject other, TriggerType type)
		{
		}

		private bool IsReactingTo(GameObject other)
		{
			return false;
		}
	}
}
