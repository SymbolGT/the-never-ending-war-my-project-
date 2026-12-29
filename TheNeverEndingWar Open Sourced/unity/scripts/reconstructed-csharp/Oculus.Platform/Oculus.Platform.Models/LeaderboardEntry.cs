using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000136")]
public class LeaderboardEntry
{
	[JsonProperty("display_score")]
	[Preserve]
	[Token(Token = "0x170000DD")]
	[field: Token(Token = "0x40003AA")]
	[field: FieldOffset(Offset = "0x10")]
	public string DisplayScore
	{
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x2F96290", Offset = "0x2F92290", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x2F96298", Offset = "0x2F92298", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("extra_data_base64")]
	[Preserve]
	[Token(Token = "0x170000DE")]
	[field: Token(Token = "0x40003AB")]
	[field: FieldOffset(Offset = "0x18")]
	public byte[] ExtraData
	{
		[Token(Token = "0x6000587")]
		[Address(RVA = "0x2F962A0", Offset = "0x2F922A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000588")]
		[Address(RVA = "0x2F962A8", Offset = "0x2F922A8", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000DF")]
	[field: Token(Token = "0x40003AC")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong ID
	{
		[Token(Token = "0x6000589")]
		[Address(RVA = "0x2F962B0", Offset = "0x2F922B0", Length = "0x8")]
		get;
		[Token(Token = "0x600058A")]
		[Address(RVA = "0x2F962B8", Offset = "0x2F922B8", Length = "0x8")]
		set;
	}

	[JsonProperty("rank")]
	[Preserve]
	[Token(Token = "0x170000E0")]
	[field: Token(Token = "0x40003AD")]
	[field: FieldOffset(Offset = "0x28")]
	public int Rank
	{
		[Token(Token = "0x600058B")]
		[Address(RVA = "0x2F962C0", Offset = "0x2F922C0", Length = "0x8")]
		get;
		[Token(Token = "0x600058C")]
		[Address(RVA = "0x2F962C8", Offset = "0x2F922C8", Length = "0x8")]
		set;
	}

	[JsonProperty("score")]
	[Preserve]
	[Token(Token = "0x170000E1")]
	[field: Token(Token = "0x40003AE")]
	[field: FieldOffset(Offset = "0x30")]
	public long Score
	{
		[Token(Token = "0x600058D")]
		[Address(RVA = "0x2F962D0", Offset = "0x2F922D0", Length = "0x8")]
		get;
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x2F962D8", Offset = "0x2F922D8", Length = "0x8")]
		set;
	}

	[JsonProperty("supplementary_metric")]
	[Preserve]
	[Token(Token = "0x170000E2")]
	[field: Token(Token = "0x40003AF")]
	[field: FieldOffset(Offset = "0x38")]
	public SupplementaryMetric SupplementaryMetricOptional
	{
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x2F962E0", Offset = "0x2F922E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x2F962E8", Offset = "0x2F922E8", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("timestamp")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x170000E3")]
	[field: Token(Token = "0x40003B0")]
	[field: FieldOffset(Offset = "0x40")]
	public DateTime Timestamp
	{
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x2F962F0", Offset = "0x2F922F0", Length = "0x8")]
		get;
		[Token(Token = "0x6000592")]
		[Address(RVA = "0x2F962F8", Offset = "0x2F922F8", Length = "0x8")]
		set;
	}

	[JsonProperty("user")]
	[Preserve]
	[Token(Token = "0x170000E4")]
	[field: Token(Token = "0x40003B1")]
	[field: FieldOffset(Offset = "0x48")]
	public User User
	{
		[Token(Token = "0x6000593")]
		[Address(RVA = "0x2F96300", Offset = "0x2F92300", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x2F96308", Offset = "0x2F92308", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000595")]
	[Address(RVA = "0x2F96310", Offset = "0x2F92310", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x2F9636C", Offset = "0x2F9236C", Length = "0x8")]
	public LeaderboardEntry()
	{
	}
}
