using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadAtlas : MonoBehaviour
	{
		[Serializable]
		public class Item
		{
			public string name;

			public Rect region;

			public int pixelsWidth;

			public int pixelsHeight;

			public string textureGUID;
		}

		public Texture2D atlasTexture;

		public List<Item> items;

		private Dictionary<string, Item> map;

		public bool AddItem(Item item)
		{
			return false;
		}

		public void AddItemRange(IEnumerable<Item> items)
		{
		}

		public Item GetItem(string guid)
		{
			return null;
		}

		public void ClearItems()
		{
		}

		public List<Item> ListItems()
		{
			return null;
		}

		public List<string> ListItemNames()
		{
			return null;
		}

		public List<string> ListItemGUIDs()
		{
			return null;
		}

		private void Refresh()
		{
		}
	}
}
