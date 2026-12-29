using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x200008C")]
public class AnalyticsSettings
{
	[JsonProperty("difficulty")]
	[Preserve]
	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x10")]
	public string Difficulty;

	[JsonProperty("game_mode")]
	[Preserve]
	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x18")]
	public string GameMode;

	[JsonProperty("cosmetics")]
	[Preserve]
	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x20")]
	public string[] Cosmetics;

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x2F6BA9C", Offset = "0x2F67A9C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x2F6BAF8", Offset = "0x2F67AF8", Length = "0x8")]
	public AnalyticsSettings()
	{
	}

	[Preserve]
	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x2F6BB00", Offset = "0x2F67B00", Length = "0x8")]
	public void SetDifficulty(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x2F6BB08", Offset = "0x2F67B08", Length = "0x8")]
	public void SetGameMode(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x2F6BB10", Offset = "0x2F67B10", Length = "0x8")]
	public void SetCosmetics(string[] value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x2F6BB18", Offset = "0x2F67B18", Length = "0x14")]
	~AnalyticsSettings()
	{
		base.Finalize();
	}
}
