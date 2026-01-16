using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadTransform
	{
		public delegate bool Predicate<T>(T t);

		public static bool registerUndo;

		public static bool instantiating { get; set; }

		public static T CreateChild<T>(Transform parent, string name, bool disabled = false) where T : Component
		{
			return null;
		}

		public static T GetOrCreateChild<T>(Transform parent, string name) where T : Component
		{
			return null;
		}

		public static T CreateChild<T>(Transform parent, string name, T template) where T : Component
		{
			return null;
		}

		public static T GetOrCreateChild<T>(Transform parent, string name, T template) where T : Component
		{
			return null;
		}

		public static GameObject CreateChild(Transform parent, string name)
		{
			return null;
		}

		public static GameObject CreateChild(Transform parent, string name, GameObject template)
		{
			return null;
		}

		public static T FindChild<T>(Transform parent) where T : Component
		{
			return null;
		}

		public static T FindChild<T>(Transform parent, int depth) where T : Component
		{
			return null;
		}

		public static T FindChild<T>(Transform parent, Predicate<T> predicate) where T : Component
		{
			return null;
		}

		public static T FindChild<T>(Transform parent, Predicate<T> predicate, int depth) where T : Component
		{
			return null;
		}

		private static T FindChild<T>(Transform parent, Predicate<T> predicate, int depth, int currDepth) where T : Component
		{
			return null;
		}

		public static T FindChildWithName<T>(Transform parent, string name) where T : Component
		{
			return null;
		}

		public static List<T> FindChildren<T>(Transform parent) where T : Component
		{
			return null;
		}

		public static List<T> FindChildren<T>(Transform parent, Predicate<T> predicate) where T : Component
		{
			return null;
		}

		public static List<T> FindChildren<T>(Transform parent, Predicate<T> predicate, int depth) where T : Component
		{
			return null;
		}

		private static List<T> FindChildren<T>(Transform parent, Predicate<T> predicate, int depth, int currDepth) where T : Component
		{
			return null;
		}

		public static void FindChildren<T>(Transform parent, ref MadList<T> output) where T : Component
		{
		}

		public static void FindChildren<T>(Transform parent, Predicate<T> predicate, ref MadList<T> output) where T : Component
		{
		}

		public static void FindChildren<T>(Transform parent, Predicate<T> predicate, int depth, ref MadList<T> output) where T : Component
		{
		}

		private static void FindChildren<T>(Transform parent, Predicate<T> predicate, int depth, int currDepth, ref MadList<T> output) where T : Component
		{
		}

		public static T FindParent<T>(Transform t) where T : Component
		{
			return null;
		}

		public static T FindParent<T>(Transform t, int depth) where T : Component
		{
			return null;
		}

		public static T FindParent<T>(Transform t, Predicate<T> predicate) where T : Component
		{
			return null;
		}

		public static T FindParent<T>(Transform t, int depth, Predicate<T> predicate) where T : Component
		{
			return null;
		}

		public static void SetLocalScale(Transform transform, float scale)
		{
		}

		public static void SetLocalScale(Transform transform, float x, float y, float z)
		{
		}

		public static void SetLocalScale(Transform transform, Vector3 localScale)
		{
		}

		public static void SetPosition(Transform transform, Vector3 position)
		{
		}

		public static void SetLocalPosition(Transform transform, Vector3 localPosition)
		{
		}

		public static void SetLocalEulerAngles(Transform transform, Vector3 localEulerAngles)
		{
		}

		public static void SetRotation(Transform transform, Quaternion rotation)
		{
		}

		public static void SetLocalRotation(Transform transform, Quaternion localRotation)
		{
		}
	}
}
