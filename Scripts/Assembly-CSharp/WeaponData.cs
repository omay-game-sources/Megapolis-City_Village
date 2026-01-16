using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[Serializable]
public class WeaponData
{
	public string name;

	public Sprite icon;

	public Sprite iconEvo;

	public ObscuredInt level;

	public ObscuredBool isEvolved;

	public ObscuredInt kill;

	public ObscuredInt killRequired;

	public ObscuredInt piece;

	public ObscuredInt piecePirce;

	public ObscuredFloat moveSpeed;

	public ObscuredFloat moveSpeedAdd;

	public ObscuredFloat moveSpeedEvo;

	public ObscuredFloat rollSpeed;

	public ObscuredFloat rollSpeedAdd;

	public ObscuredFloat rollSpeedEvo;

	public ObscuredFloat axeSpeed;

	public ObscuredFloat axeSpeedAdd;

	public ObscuredFloat axeSpeedEvo;

	public ObscuredFloat axeSize;

	public ObscuredFloat axeSizeAdd;

	public ObscuredFloat axeSizeEvo;

	public ObscuredFloat axeRange;

	public ObscuredFloat axeRangeAdd;

	public ObscuredFloat axeRangeEvo;

	public ObscuredFloat swordSpeed;

	public ObscuredFloat swordSpeedAdd;

	public ObscuredFloat swordSpeedEvo;

	public ObscuredFloat swordSize;

	public ObscuredFloat swordSizeAdd;

	public ObscuredFloat swordSizeEvo;

	public ObscuredInt swordRequirdLevel;

	public ObscuredInt swordRequirdLevelEvo;

	public ObscuredInt shieldRequirdLevel;

	public ObscuredInt shieldRequirdLevelEvo;

	public ObscuredInt fireRequirdLevel;

	public ObscuredInt fireRequirdLevelEvo;

	public ObscuredBool swordImmunity;

	public ObscuredBool fireImmunity;
}
