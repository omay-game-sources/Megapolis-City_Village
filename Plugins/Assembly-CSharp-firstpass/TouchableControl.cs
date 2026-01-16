using System;
using UnityEngine;

[Serializable]
public class TouchableControl
{
	public bool initiallyDisabled;

	public bool initiallyHidden;

	protected bool enabled;

	protected bool visible;

	public int prio;

	public float hitDistScale;

	public string name;

	public bool disableGui;

	public int guiDepth;

	public int layoutBoxId;

	public bool acceptSharedTouches;

	protected TouchController joy;

	public virtual void Init(TouchController joy)
	{
	}

	public virtual TouchController.HitTestResult HitTest(Vector2 pos, int touchId)
	{
		return default(TouchController.HitTestResult);
	}

	public virtual TouchController.EventResult OnTouchStart(int touchId, Vector2 pos)
	{
		return default(TouchController.EventResult);
	}

	public virtual TouchController.EventResult OnTouchEnd(int touchId, bool cancel = false)
	{
		return default(TouchController.EventResult);
	}

	public virtual TouchController.EventResult OnTouchMove(int touchId, Vector2 pos)
	{
		return default(TouchController.EventResult);
	}

	public virtual void OnReset()
	{
	}

	public virtual void OnPrePoll()
	{
	}

	public virtual void OnPostPoll()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnLayoutAddContent()
	{
	}

	public virtual void OnLayout()
	{
	}

	public virtual void DrawGUI()
	{
	}

	public virtual void ReleaseTouches()
	{
	}

	public virtual void TakeoverTouches(TouchableControl controlToUntouch)
	{
	}

	public virtual void ResetRect()
	{
	}

	public void DisableGUI()
	{
	}

	public void EnableGUI()
	{
	}

	public bool DefaultGUIEnabled()
	{
		return false;
	}

	public bool Enabled()
	{
		return false;
	}

	public virtual void Enable(bool skipAnimation)
	{
	}

	public void Enable()
	{
	}

	public virtual void Disable(bool skipAnimation)
	{
	}

	public void Disable()
	{
	}

	public virtual void Show(bool skipAnim)
	{
	}

	public void Show()
	{
	}

	public virtual void Hide(bool skipAnim)
	{
	}

	public void Hide()
	{
	}
}
