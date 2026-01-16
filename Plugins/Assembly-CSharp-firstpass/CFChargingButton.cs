using System;

[Serializable]
public class CFChargingButton
{
	public string buttonName;

	public float maxChargeTime;

	public bool autoReleaseWhenMaxed;

	private float powerCur;

	private float powerAtRelease;

	private float timeSincePress;

	private bool pressedCur;

	private bool pressedPrev;

	private bool chargingCur;

	private bool chargingPrev;

	public CFChargingButton()
	{
	}

	public CFChargingButton(string buttonName, float maxTime, bool autoRelease)
	{
	}

	public float GetCurPower()
	{
		return 0f;
	}

	public float GetPowerAtRelease()
	{
		return 0f;
	}

	public bool IsCharging()
	{
		return false;
	}

	public bool JustReleased()
	{
		return false;
	}

	public bool JustPressed()
	{
		return false;
	}

	private bool GetButton()
	{
		return false;
	}

	private bool GetButtonDown()
	{
		return false;
	}

	private bool GetButtonUp()
	{
		return false;
	}

	public void Reset()
	{
	}

	public void Update()
	{
	}
}
