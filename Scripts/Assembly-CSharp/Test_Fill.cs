using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Tweens;

public class Test_Fill : MonoBehaviour
{
	public Image imageComponent;

	public float Duration;

	public TweenEasing Easing;

	[NonSerialized]
	private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

	protected Test_Fill()
	{
	}

	protected void OnEnable()
	{
	}

	protected void SetFillAmount(float amount)
	{
	}

	protected void OnTweenFinished()
	{
	}

	protected void StartTween(float targetFloat, float duration)
	{
	}
}
