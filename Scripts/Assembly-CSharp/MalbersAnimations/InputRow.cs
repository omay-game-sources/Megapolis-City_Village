using System;
using UnityEngine;

namespace MalbersAnimations
{
	[Serializable]
	public class InputRow
	{
		public bool active;

		public string name;

		public InputType type;

		public string input;

		public KeyCode key;

		public InputButton GetPressed;

		public bool GetInput => false;

		public void SetInputType(InputType type)
		{
		}

		public InputRow(string i)
		{
		}

		public InputRow(KeyCode k)
		{
		}

		public InputRow(string i, KeyCode k)
		{
		}

		public InputRow(string i, KeyCode k, InputButton pressed)
		{
		}
	}
}
