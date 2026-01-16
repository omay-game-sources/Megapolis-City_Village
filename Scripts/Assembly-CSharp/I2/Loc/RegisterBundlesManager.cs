using UnityEngine;

namespace I2.Loc
{
	public class RegisterBundlesManager : MonoBehaviour, IResourceManager_Bundles
	{
		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		public T LoadFromBundle<T>(string path) where T : Object
		{
			return null;
		}
	}
}
