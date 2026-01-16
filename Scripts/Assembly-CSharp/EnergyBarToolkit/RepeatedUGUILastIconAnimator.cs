using System.Collections;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class RepeatedUGUILastIconAnimator : MonoBehaviour
	{
		public float animationTime;

		public float scaleFrom;

		public float scaleTo;

		public float alphaFrom;

		public float alphaTo;

		private MadiTween.EaseType scaleEaseType;

		private RepeatedRendererUGUI barRenderer;

		public MadiTween.EaseType easeType
		{
			get
			{
				return default(MadiTween.EaseType);
			}
			set
			{
			}
		}

		private void Start()
		{
		}

		public IEnumerator Anim()
		{
			return null;
		}
	}
}
