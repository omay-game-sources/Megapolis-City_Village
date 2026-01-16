using UnityEngine;

namespace MalbersAnimations
{
	[CreateAssetMenu]
	public class Actions : ScriptableObject
	{
		[SerializeField]
		public ActionsEmotions[] actions;
	}
}
