using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000B4")]
public class MetricEventInput
{
	[JsonProperty("seg_id")]
	[Preserve]
	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x10")]
	public string SegId;

	[JsonProperty("timestamp")]
	[Preserve]
	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x18")]
	public long Timestamp;

	[JsonProperty("seq_num")]
	[Preserve]
	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x20")]
	public long SeqNum;

	[JsonProperty("metric_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<MetricType>))]
	[Preserve]
	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x28")]
	public MetricType MetricType;

	[JsonProperty("metric_name")]
	[Preserve]
	[Token(Token = "0x40001E9")]
	[FieldOffset(Offset = "0x30")]
	public string MetricName;

	[JsonProperty("value")]
	[Preserve]
	[Token(Token = "0x40001EA")]
	[FieldOffset(Offset = "0x38")]
	public float Value;

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x40001EB")]
	[FieldOffset(Offset = "0x40")]
	public PositionInput Position;

	[Token(Token = "0x6000275")]
	[Address(RVA = "0x2F7CA9C", Offset = "0x2F78A9C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000276")]
	[Address(RVA = "0x2F7CAF8", Offset = "0x2F78AF8", Length = "0x8")]
	public MetricEventInput()
	{
	}

	[Preserve]
	[Token(Token = "0x6000277")]
	[Address(RVA = "0x2F7CB00", Offset = "0x2F78B00", Length = "0x8")]
	public void SetSegId(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000278")]
	[Address(RVA = "0x2F7CB08", Offset = "0x2F78B08", Length = "0x8")]
	public void SetTimestamp(long value)
	{
		Timestamp = value;
	}

	[Preserve]
	[Token(Token = "0x6000279")]
	[Address(RVA = "0x2F7CB10", Offset = "0x2F78B10", Length = "0x8")]
	public void SetSeqNum(long value)
	{
		SeqNum = value;
	}

	[Preserve]
	[Token(Token = "0x600027A")]
	[Address(RVA = "0x2F7CB18", Offset = "0x2F78B18", Length = "0x8")]
	public void SetMetricType(MetricType value)
	{
		MetricType = value;
	}

	[Preserve]
	[Token(Token = "0x600027B")]
	[Address(RVA = "0x2F7CB20", Offset = "0x2F78B20", Length = "0x8")]
	public void SetMetricName(string value)
	{
		object obj = this + 48;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x600027C")]
	[Address(RVA = "0x2F7CB28", Offset = "0x2F78B28", Length = "0x8")]
	public void SetValue(float value)
	{
		Value = value;
	}

	[Preserve]
	[Token(Token = "0x600027D")]
	[Address(RVA = "0x2F7CB30", Offset = "0x2F78B30", Length = "0x8")]
	public void SetPosition(PositionInput value)
	{
		object obj = this + 64;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600027E")]
	[Address(RVA = "0x2F7CB38", Offset = "0x2F78B38", Length = "0x14")]
	~MetricEventInput()
	{
		base.Finalize();
	}
}
