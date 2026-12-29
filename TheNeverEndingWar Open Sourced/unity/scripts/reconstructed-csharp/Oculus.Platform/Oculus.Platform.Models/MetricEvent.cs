using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000130")]
public class MetricEvent
{
	[JsonProperty("seg_id")]
	[Preserve]
	[Token(Token = "0x170000C3")]
	[field: Token(Token = "0x4000390")]
	[field: FieldOffset(Offset = "0x10")]
	public string SegId
	{
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x2F95EB4", Offset = "0x2F91EB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x2F95EBC", Offset = "0x2F91EBC", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("timestamp")]
	[Preserve]
	[Token(Token = "0x170000C4")]
	[field: Token(Token = "0x4000391")]
	[field: FieldOffset(Offset = "0x18")]
	public long Timestamp
	{
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x2F95EC4", Offset = "0x2F91EC4", Length = "0x8")]
		get;
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x2F95ECC", Offset = "0x2F91ECC", Length = "0x8")]
		set;
	}

	[JsonProperty("seq_num")]
	[Preserve]
	[Token(Token = "0x170000C5")]
	[field: Token(Token = "0x4000392")]
	[field: FieldOffset(Offset = "0x20")]
	public long SeqNum
	{
		[Token(Token = "0x600054A")]
		[Address(RVA = "0x2F95ED4", Offset = "0x2F91ED4", Length = "0x8")]
		get;
		[Token(Token = "0x600054B")]
		[Address(RVA = "0x2F95EDC", Offset = "0x2F91EDC", Length = "0x8")]
		set;
	}

	[JsonProperty("metric_type")]
	[Preserve]
	[Token(Token = "0x170000C6")]
	[field: Token(Token = "0x4000393")]
	[field: FieldOffset(Offset = "0x28")]
	public MetricType MetricType
	{
		[Token(Token = "0x600054C")]
		[Address(RVA = "0x2F95EE4", Offset = "0x2F91EE4", Length = "0x8")]
		get;
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x2F95EEC", Offset = "0x2F91EEC", Length = "0x8")]
		set;
	}

	[JsonProperty("metric_name")]
	[Preserve]
	[Token(Token = "0x170000C7")]
	[field: Token(Token = "0x4000394")]
	[field: FieldOffset(Offset = "0x30")]
	public string MetricName
	{
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x2F95EF4", Offset = "0x2F91EF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x2F95EFC", Offset = "0x2F91EFC", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("value")]
	[Preserve]
	[Token(Token = "0x170000C8")]
	[field: Token(Token = "0x4000395")]
	[field: FieldOffset(Offset = "0x38")]
	public float Value
	{
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x2F95F04", Offset = "0x2F91F04", Length = "0x8")]
		get;
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x2F95F0C", Offset = "0x2F91F0C", Length = "0x8")]
		set;
	}

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x170000C9")]
	[field: Token(Token = "0x4000396")]
	[field: FieldOffset(Offset = "0x40")]
	public Position PositionOptional
	{
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x2F95F14", Offset = "0x2F91F14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x2F95F1C", Offset = "0x2F91F1C", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x2F95F24", Offset = "0x2F91F24", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x2F95F80", Offset = "0x2F91F80", Length = "0x8")]
	public MetricEvent()
	{
	}
}
