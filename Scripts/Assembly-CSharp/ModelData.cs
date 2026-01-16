using System;
using CodeStage.AntiCheat.ObscuredTypes;

[Serializable]
public class ModelData
{
	public string modelName;

	public string name;

	public ObscuredBool unlocked;

	public ObscuredInt price;

	public ObscuredInt priceCash;

	public ObscuredInt requiredShare;

	public ObscuredInt requiredTotalKills;

	public ObscuredInt requiredKills;

	public ObscuredInt requiredScore;

	public ObscuredInt requiredTime;

	public int skillType;
}
