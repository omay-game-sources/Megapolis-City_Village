using System;
using System.Collections.Generic;
using UnityEngine;

namespace LPWAsset
{
	public class LPWNormalSolver
	{
		private struct LPWPointDataEntry
		{
			public int triIdx;

			public int vertIdx;

			public LPWPointDataEntry(int triIdx, int vertIdx)
			{
				this.triIdx = 0;
				this.vertIdx = 0;
			}
		}

		private struct LPWPoint
		{
			public int idx;

			public int count;

			public LPWPoint(int idx, int count)
			{
				this.idx = 0;
				this.count = 0;
			}
		}

		private struct LPWPair : IEquatable<LPWPair>
		{
			public int x;

			public int y;

			public LPWPair(int i, int j)
			{
				x = 0;
				y = 0;
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public bool Equals(LPWPair p)
			{
				return false;
			}
		}

		private struct LPWPosition : IEquatable<LPWPosition>
		{
			private readonly long _x;

			private readonly long _y;

			private readonly long _z;

			private const int Tolerance = 100000;

			public LPWPosition(Vector3 position)
			{
				_x = 0L;
				_y = 0L;
				_z = 0L;
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public bool Equals(LPWPosition key)
			{
				return false;
			}
		}

		private List<Vector3> triNormals;

		private List<LPWPointDataEntry> pointData;

		private List<LPWPoint> points;

		private Dictionary<LPWPosition, int> pointsDict;

		private Dictionary<int, int> toMerge;

		private Dictionary<int, int> idxDict;

		private List<Vector3> newVerts;

		private List<Vector3> newNormals;

		private List<Color32> newColors;

		private List<int> newTris;

		public void Recalculate(List<Vector3> normals, List<Vector3> vertices, List<int> triangles)
		{
		}

		private bool EqualApprox(Vector3 a, Vector3 b)
		{
			return false;
		}

		private void AddData(Vector3 v, int triIdx, int vertIdx)
		{
		}

		private void AddPoint(Vector3 v)
		{
		}
	}
}
