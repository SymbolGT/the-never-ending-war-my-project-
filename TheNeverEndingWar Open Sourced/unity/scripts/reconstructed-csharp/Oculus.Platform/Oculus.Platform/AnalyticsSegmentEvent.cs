using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x200008B")]
public class AnalyticsSegmentEvent
{
	[JsonProperty("timestamp")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x10")]
	public DateTime Timestamp;

	[JsonProperty("segment_id")]
	[Preserve]
	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x18")]
	public string SegmentId;

	[JsonProperty("segment_name")]
	[Preserve]
	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x20")]
	public string SegmentName;

	[JsonProperty("segment_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AnalyticsSegmentType>))]
	[Preserve]
	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x28")]
	public AnalyticsSegmentType SegmentType;

	[JsonProperty("event_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AnalyticsSegmentEventType>))]
	[Preserve]
	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x2C")]
	public AnalyticsSegmentEventType EventType;

	[JsonProperty("duration")]
	[Preserve]
	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x30")]
	public float Duration;

	[JsonProperty("sequence_number")]
	[Preserve]
	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x34")]
	public int SequenceNumber;

	[JsonProperty("build_version")]
	[Preserve]
	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x38")]
	public string BuildVersion;

	[JsonProperty("settings")]
	[Preserve]
	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x40")]
	public AnalyticsSettings Settings;

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x48")]
	public AnalyticsPosition Position;

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x2F6B9D4", Offset = "0x2F679D4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x2F6BA30", Offset = "0x2F67A30", Length = "0x8")]
	public AnalyticsSegmentEvent()
	{
	}

	[Preserve]
	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x2F6BA38", Offset = "0x2F67A38", Length = "0x8")]
	public void SetTimestamp(DateTime value)
	{
		Timestamp = value;
	}

	[Preserve]
	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x2F6BA40", Offset = "0x2F67A40", Length = "0x8")]
	public void SetSegmentId(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x2F6BA48", Offset = "0x2F67A48", Length = "0x8")]
	public void SetSegmentName(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001BB")]
	[Address(RVA = "0x2F6BA50", Offset = "0x2F67A50", Length = "0x8")]
	public void SetSegmentType(AnalyticsSegmentType value)
	{
		SegmentType = value;
	}

	[Preserve]
	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x2F6BA58", Offset = "0x2F67A58", Length = "0x8")]
	public void SetEventType(AnalyticsSegmentEventType value)
	{
		EventType = value;
	}

	[Preserve]
	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x2F6BA60", Offset = "0x2F67A60", Length = "0x8")]
	public void SetDuration(float value)
	{
		Duration = value;
	}

	[Preserve]
	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x2F6BA68", Offset = "0x2F67A68", Length = "0x8")]
	public void SetSequenceNumber(int value)
	{
		SequenceNumber = value;
	}

	[Preserve]
	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x2F6BA70", Offset = "0x2F67A70", Length = "0x8")]
	public void SetBuildVersion(string value)
	{
		object obj = this + 56;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x2F6BA78", Offset = "0x2F67A78", Length = "0x8")]
	public void SetSettings(AnalyticsSettings value)
	{
		object obj = this + 64;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x2F6BA80", Offset = "0x2F67A80", Length = "0x8")]
	public void SetPosition(AnalyticsPosition value)
	{
		object obj = this + 72;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x2F6BA88", Offset = "0x2F67A88", Length = "0x14")]
	~AnalyticsSegmentEvent()
	{
		base.Finalize();
	}
}
