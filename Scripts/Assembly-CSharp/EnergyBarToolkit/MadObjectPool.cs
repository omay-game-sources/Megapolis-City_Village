using System.Collections.Generic;

namespace EnergyBarToolkit
{
	public class MadObjectPool<T>
	{
		private class Item
		{
			public bool free;

			public T obj;

			public Item(T obj)
			{
			}
		}

		private List<Item> list;

		public MadObjectPool(int capacity)
		{
		}

		public void Add(T obj)
		{
		}

		public bool CanTake()
		{
			return false;
		}

		public T Take()
		{
			return default(T);
		}

		public void Release(T obj)
		{
		}

		private int FindFree()
		{
			return 0;
		}

		private int Find(T obj)
		{
			return 0;
		}
	}
}
