using System;
using System.Collections.Generic;

namespace EnergyBarToolkit
{
	public class MadNaturalSortComparer : IComparer<string>, IDisposable
	{
		private readonly bool isAscending;

		private Dictionary<string, string[]> table;

		public MadNaturalSortComparer(bool inAscendingOrder = true)
		{
		}

		public int Compare(string x, string y)
		{
			return 0;
		}

		int IComparer<string>.Compare(string x, string y)
		{
			return 0;
		}

		private static int PartCompare(string left, string right)
		{
			return 0;
		}

		public void Dispose()
		{
		}
	}
}
