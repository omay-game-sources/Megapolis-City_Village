using System.Collections.Generic;
using UnityEngine;

namespace LPWAsset
{
	[ExecuteInEditMode]
	public class LowPolyWaterScript : MonoBehaviour
	{
		public enum GridType
		{
			Hexagonal = 0,
			Square = 1,
			HexagonalLOD = 2,
			Custom = 3
		}

		public enum GridTypeLite
		{
			Hexagonal = 0,
			Square = 1
		}

		public GridType gridType;

		public float LOD;

		public float LODPower;

		public Mesh customMesh;

		public Material material;

		public Light sun;

		public int sizeX;

		public int sizeZ;

		public float noise;

		public bool enableReflection;

		public bool enableRefraction;

		public LPWReflectionParams reflection;

		public bool receiveShadows;

		private static bool enableDisplace;

		private const int maxVerts = 65535;

		private const float sin60 = 0.8660254f;

		private const float inv_tan60 = 0.57735026f;

		private static bool hideChildObjects_;

		[HideInInspector]
		public float waveScale;

		[HideInInspector]
		public GridTypeLite gridTypeLite;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void CleanUp()
		{
		}

		private void Destroy_(Object o)
		{
		}

		public void Generate()
		{
		}

		private float Encode(Vector3 v)
		{
			return 0f;
		}

		private void BakeCustomMesh(Mesh originalMesh, float rotation = 0f)
		{
		}

		private void BakeMesh(List<Vector3> verts, List<int> inds, float rotation = 0f)
		{
		}

		private void BakeUVs(List<Vector3> verts, List<MeshFilter> mfs)
		{
		}

		private void BakeUVsV4(List<Vector3> verts, List<MeshFilter> mfs)
		{
		}

		private Vector3 ApplyLOD(Vector3 v, float dist)
		{
			return default(Vector3);
		}

		private Vector3 AddNoise(Vector3 v)
		{
			return default(Vector3);
		}

		private void Add(List<Vector3> verts, Vector3 toAdd, float delta)
		{
		}

		private void GenerateSquare()
		{
		}

		private void GenerateHexagonal()
		{
		}
	}
}
