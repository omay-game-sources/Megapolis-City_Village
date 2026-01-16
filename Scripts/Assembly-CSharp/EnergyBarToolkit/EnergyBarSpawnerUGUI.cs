using System;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class EnergyBarSpawnerUGUI : MonoBehaviour
	{
		public enum FindCanvasMethod
		{
			ByTag = 0,
			ByPath = 1,
			ByType = 2
		}

		public EnergyBarUGUIBase barPrefab;

		public Transform attachPoint;

		public ObjectFinder canvas;

		public ObjectFinder worldCamera;

		public bool updateLookupReference;

		public bool networkInstantiate;

		public int networkGroup;

		[NonSerialized]
		[HideInInspector]
		public EnergyBarUGUIBase instance;

		public static EnergyBarUGUIBase Instantiate(UnityEngine.Object parent, EnergyBarUGUIBase barPrefab, ObjectFinder canvasFinder, ObjectFinder cameraFinder, Transform attachPoint, bool networkInstantiate, int networkGroup, bool updateLookupReference)
		{
			return null;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
