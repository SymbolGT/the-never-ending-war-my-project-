using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000133")]
public class SegmentSettings
{
	[JsonProperty("cosmetics")]
	[Preserve]
	[Token(Token = "0x170000D7")]
	[field: Token(Token = "0x40003A4")]
	[field: FieldOffset(Offset = "0x10")]
	public string[] Cosmetics
	{
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x2F96120", Offset = "0x2F92120", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x2F96128", Offset = "0x2F92128", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("difficulty")]
	[Preserve]
	[Token(Token = "0x170000D8")]
	[field: Token(Token = "0x40003A5")]
	[field: FieldOffset(Offset = "0x18")]
	public string Difficulty
	{
		[Token(Token = "0x6000576")]
		[Address(RVA = "0x2F96130", Offset = "0x2F92130", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000577")]
		[Address(RVA = "0x2F96138", Offset = "0x2F92138", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("game_mode")]
	[Preserve]
	[Token(Token = "0x170000D9")]
	[field: Token(Token = "0x40003A6")]
	[field: FieldOffset(Offset = "0x20")]
	public string GameMode
	{
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x2F96140", Offset = "0x2F92140", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x2F96148", Offset = "0x2F92148", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600057A")]
	[Address(RVA = "0x2F96150", Offset = "0x2F92150", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600057B")]
	[Address(RVA = "0x2F961AC", Offset = "0x2F921AC", Length = "0x8")]
	public SegmentSettings()
	{
	}
}
