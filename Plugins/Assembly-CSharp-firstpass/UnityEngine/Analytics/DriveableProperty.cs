using System;
using System.Collections.Generic;

namespace UnityEngine.Analytics
{
	[Serializable]
	public class DriveableProperty
	{
		[Serializable]
		public class FieldWithRemoteSettingsKey
		{
			[SerializeField]
			private Object m_Target;

			[SerializeField]
			private string m_FieldPath;

			[SerializeField]
			private string m_RSKeyName;

			[SerializeField]
			private string m_Type;

			public Object target
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public string fieldPath
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public string rsKeyName
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public string type
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public object SetValueRecursive(object val, object target, string path)
			{
				return null;
			}

			public void SetValue(object val)
			{
			}
		}

		[SerializeField]
		private List<FieldWithRemoteSettingsKey> m_Fields;

		public List<FieldWithRemoteSettingsKey> fields
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
