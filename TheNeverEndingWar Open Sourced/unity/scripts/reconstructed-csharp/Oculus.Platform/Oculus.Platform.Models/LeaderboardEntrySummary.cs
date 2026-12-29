using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000139")]
public class LeaderboardEntrySummary
{
	[JsonProperty("worst_score")]
	[JsonConverter(typeof(LenientNullableInt64Converter))]
	[Preserve]
	[Token(Token = "0x170000E6")]
	[field: Token(Token = "0x40003B5")]
	[field: FieldOffset(Offset = "0x10")]
	public long? WorstScore
	{
		[Token(Token = "0x600059E")]
		[Address(RVA = "0x2F965E4", Offset = "0x2F925E4", Length = "0xC")]
		get;
		[Token(Token = "0x600059F")]
		[Address(RVA = "0x2F965F0", Offset = "0x2F925F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005A0")]
	[Address(RVA = "0x2F965F8", Offset = "0x2F925F8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005A1")]
	[Address(RVA = "0x2F96654", Offset = "0x2F92654", Length = "0x8")]
	public LeaderboardEntrySummary()
	{
	}
}
