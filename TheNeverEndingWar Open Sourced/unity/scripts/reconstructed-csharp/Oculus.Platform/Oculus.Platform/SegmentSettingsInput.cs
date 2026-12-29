using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000B7")]
public class SegmentSettingsInput
{
	[JsonProperty("cosmetics")]
	[Preserve]
	[Token(Token = "0x40001F9")]
	[FieldOffset(Offset = "0x10")]
	public string[] Cosmetics;

	[JsonProperty("difficulty")]
	[Preserve]
	[Token(Token = "0x40001FA")]
	[FieldOffset(Offset = "0x18")]
	public string Difficulty;

	[JsonProperty("game_mode")]
	[Preserve]
	[Token(Token = "0x40001FB")]
	[FieldOffset(Offset = "0x20")]
	public string GameMode;

	[Token(Token = "0x6000292")]
	[Address(RVA = "0x2F7CCA4", Offset = "0x2F78CA4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000293")]
	[Address(RVA = "0x2F7CD00", Offset = "0x2F78D00", Length = "0x8")]
	public SegmentSettingsInput()
	{
	}

	[Preserve]
	[Token(Token = "0x6000294")]
	[Address(RVA = "0x2F7CD08", Offset = "0x2F78D08", Length = "0x8")]
	public void SetCosmetics(string[] value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000295")]
	[Address(RVA = "0x2F7CD10", Offset = "0x2F78D10", Length = "0x8")]
	public void SetDifficulty(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000296")]
	[Address(RVA = "0x2F7CD18", Offset = "0x2F78D18", Length = "0x8")]
	public void SetGameMode(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000297")]
	[Address(RVA = "0x2F7CD20", Offset = "0x2F78D20", Length = "0x14")]
	~SegmentSettingsInput()
	{
		base.Finalize();
	}
}
