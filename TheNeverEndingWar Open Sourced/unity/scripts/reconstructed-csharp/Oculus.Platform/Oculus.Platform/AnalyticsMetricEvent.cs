using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000089")]
public class AnalyticsMetricEvent
{
	[JsonProperty("timestamp")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x10")]
	public DateTime Timestamp;

	[JsonProperty("segment_id")]
	[Preserve]
	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x18")]
	public string SegmentId;

	[JsonProperty("metric_name")]
	[Preserve]
	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x20")]
	public string MetricName;

	[JsonProperty("metric_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AnalyticsMetricType>))]
	[Preserve]
	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x28")]
	public AnalyticsMetricType MetricType;

	[JsonProperty("value")]
	[Preserve]
	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x2C")]
	public float Value;

	[JsonProperty("sequence_number")]
	[Preserve]
	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x30")]
	public int SequenceNumber;

	[JsonProperty("build_version")]
	[Preserve]
	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x38")]
	public string BuildVersion;

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x40")]
	public AnalyticsPosition Position;

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x2F6B88C", Offset = "0x2F6788C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x2F6B8E8", Offset = "0x2F678E8", Length = "0x8")]
	public AnalyticsMetricEvent()
	{
	}

	[Preserve]
	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x2F6B8F0", Offset = "0x2F678F0", Length = "0x8")]
	public void SetTimestamp(DateTime value)
	{
		Timestamp = value;
	}

	[Preserve]
	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x2F6B8F8", Offset = "0x2F678F8", Length = "0x8")]
	public void SetSegmentId(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x2F6B900", Offset = "0x2F67900", Length = "0x8")]
	public void SetMetricName(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x2F6B908", Offset = "0x2F67908", Length = "0x8")]
	public void SetMetricType(AnalyticsMetricType value)
	{
		MetricType = value;
	}

	[Preserve]
	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x2F6B910", Offset = "0x2F67910", Length = "0x8")]
	public void SetValue(float value)
	{
		Value = value;
	}

	[Preserve]
	[Token(Token = "0x60001AC")]
	[Address(RVA = "0x2F6B918", Offset = "0x2F67918", Length = "0x8")]
	public void SetSequenceNumber(int value)
	{
		SequenceNumber = value;
	}

	[Preserve]
	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x2F6B920", Offset = "0x2F67920", Length = "0x8")]
	public void SetBuildVersion(string value)
	{
		object obj = this + 56;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x2F6B928", Offset = "0x2F67928", Length = "0x8")]
	public void SetPosition(AnalyticsPosition value)
	{
		object obj = this + 64;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x2F6B930", Offset = "0x2F67930", Length = "0x14")]
	~AnalyticsMetricEvent()
	{
		base.Finalize();
	}
}
