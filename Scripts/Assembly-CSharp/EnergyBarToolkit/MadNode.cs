using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadNode : MonoBehaviour
	{
		[HideInInspector]
		public bool managed;

		public static bool Instantiating { get; private set; }

		private MadRootNode Root => null;

		public T CreateChild<T>(string name) where T : MadNode
		{
			return null;
		}

		public T CreateChild<T>(string name, T template) where T : MadNode
		{
			return null;
		}

		public MadNode CreateChild(string name, GameObject template)
		{
			return null;
		}

		public T FindParent<T>() where T : Component
		{
			return null;
		}
	}
}
