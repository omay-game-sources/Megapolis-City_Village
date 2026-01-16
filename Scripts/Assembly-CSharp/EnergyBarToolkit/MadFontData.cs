using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadFontData
	{
		public class Char
		{
			public char c;

			public int x;

			public int y;

			public int width;

			public int height;

			public int xOffset;

			public int yOffset;

			public int xAdvance;

			public int page;

			public int chnl;
		}

		public class Kerning
		{
			public char first;

			public char second;

			public int amount;
		}

		public Dictionary<char, Char> charTable;

		public Dictionary<char, Dictionary<char, Kerning>> kerningTable;

		public string infoFace;

		public int infoSize;

		public bool infoBold;

		public bool infoItalic;

		public string infoCharset;

		public bool infoUnicode;

		public int infoStretchH;

		public bool infoSmooth;

		public bool infoAA;

		public int[] infoPadding;

		public int[] infoSpacing;

		public int commonLineHeight;

		public int commonBase;

		public int commonScaleW;

		public int commonScaleH;

		public int commonPages;

		public bool commonPacked;

		public int pageId;

		public string pageFile;

		public int charsCount;

		public int kerningCount;

		private string lineType;

		private Dictionary<string, string> lineMap;

		private MadFontData()
		{
		}

		public static MadFontData Parse(string text, Texture2D texture)
		{
			return null;
		}

		private void DoParse(string text)
		{
		}

		private void UseLine(string line)
		{
		}

		private void ReadPair(string pair)
		{
		}

		private void ParseInfo()
		{
		}

		private void ParseCommon()
		{
		}

		private void ParsePage()
		{
		}

		private void ParseChars()
		{
		}

		private void ParseChar()
		{
		}

		private void ParseKernings()
		{
		}

		private void ParseKerning()
		{
		}

		private string GetString(string key)
		{
			return null;
		}

		private bool GetBool(string key)
		{
			return false;
		}

		private int GetInt(string key)
		{
			return 0;
		}

		private int[] GetIntArray(string key)
		{
			return null;
		}

		private string GetValue(string key)
		{
			return null;
		}

		private void DoParseLegacy(string data, Texture2D texture)
		{
		}
	}
}
