using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000132")]
public class SegmentEvent
{
	[JsonProperty("seg_id")]
	[Preserve]
	[Token(Token = "0x170000CD")]
	[field: Token(Token = "0x400039A")]
	[field: FieldOffset(Offset = "0x10")]
	public string SegId
	{
		[Token(Token = "0x600055E")]
		[Address(RVA = "0x2F9601C", Offset = "0x2F9201C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600055F")]
		[Address(RVA = "0x2F96024", Offset = "0x2F92024", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("timestamp")]
	[Preserve]
	[Token(Token = "0x170000CE")]
	[field: Token(Token = "0x400039B")]
	[field: FieldOffset(Offset = "0x18")]
	public long Timestamp
	{
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x2F9602C", Offset = "0x2F9202C", Length = "0x8")]
		get;
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x2F96034", Offset = "0x2F92034", Length = "0x8")]
		set;
	}

	[JsonProperty("seq_num")]
	[Preserve]
	[Token(Token = "0x170000CF")]
	[field: Token(Token = "0x400039C")]
	[field: FieldOffset(Offset = "0x20")]
	public long SeqNum
	{
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x2F9603C", Offset = "0x2F9203C", Length = "0x8")]
		get;
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x2F96044", Offset = "0x2F92044", Length = "0x8")]
		set;
	}

	[JsonProperty("seg_type")]
	[Preserve]
	[Token(Token = "0x170000D0")]
	[field: Token(Token = "0x400039D")]
	[field: FieldOffset(Offset = "0x28")]
	public SegmentType SegType
	{
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x2F9604C", Offset = "0x2F9204C", Length = "0x8")]
		get;
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x2F96054", Offset = "0x2F92054", Length = "0x8")]
		set;
	}

	[JsonProperty("match_id")]
	[Preserve]
	[Token(Token = "0x170000D1")]
	[field: Token(Token = "0x400039E")]
	[field: FieldOffset(Offset = "0x30")]
	public string MatchId
	{
		[Token(Token = "0x6000566")]
		[Address(RVA = "0x2F9605C", Offset = "0x2F9205C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000567")]
		[Address(RVA = "0x2F96064", Offset = "0x2F92064", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("event_type")]
	[Preserve]
	[Token(Token = "0x170000D2")]
	[field: Token(Token = "0x400039F")]
	[field: FieldOffset(Offset = "0x38")]
	public SegmentEventType EventType
	{
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x2F9606C", Offset = "0x2F9206C", Length = "0x8")]
		get;
		[Token(Token = "0x6000569")]
		[Address(RVA = "0x2F96074", Offset = "0x2F92074", Length = "0x8")]
		set;
	}

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x170000D3")]
	[field: Token(Token = "0x40003A0")]
	[field: FieldOffset(Offset = "0x40")]
	public Position PositionOptional
	{
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x2F9607C", Offset = "0x2F9207C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x2F96084", Offset = "0x2F92084", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("settings")]
	[Preserve]
	[Token(Token = "0x170000D4")]
	[field: Token(Token = "0x40003A1")]
	[field: FieldOffset(Offset = "0x48")]
	public SegmentSettings SettingsOptional
	{
		[Token(Token = "0x600056C")]
		[Address(RVA = "0x2F9608C", Offset = "0x2F9208C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x2F96094", Offset = "0x2F92094", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("duration_s")]
	[Preserve]
	[Token(Token = "0x170000D5")]
	[field: Token(Token = "0x40003A2")]
	[field: FieldOffset(Offset = "0x50")]
	public float DurationS
	{
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x2F9609C", Offset = "0x2F9209C", Length = "0x8")]
		get;
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x2F960A4", Offset = "0x2F920A4", Length = "0x8")]
		set;
	}

	[JsonProperty("seg_name")]
	[Preserve]
	[Token(Token = "0x170000D6")]
	[field: Token(Token = "0x40003A3")]
	[field: FieldOffset(Offset = "0x58")]
	public string SegName
	{
		[Token(Token = "0x6000570")]
		[Address(RVA = "0x2F960AC", Offset = "0x2F920AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x2F960B4", Offset = "0x2F920B4", Length = "0x8")]
		set
		{
			object obj = this + 88;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000572")]
	[Address(RVA = "0x2F960BC", Offset = "0x2F920BC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000573")]
	[Address(RVA = "0x2F96118", Offset = "0x2F92118", Length = "0x8")]
	public SegmentEvent()
	{
	}
}
