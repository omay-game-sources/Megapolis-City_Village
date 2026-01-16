using System;

namespace ControlFreak2
{
	public struct TextLog
	{
		public string filePath;

		public DateTime startDate;

		public bool Init(string filePath, bool autoPath = false)
		{
			return false;
		}

		public bool Log(string msg, bool autoTime = true)
		{
			return false;
		}
	}
}
