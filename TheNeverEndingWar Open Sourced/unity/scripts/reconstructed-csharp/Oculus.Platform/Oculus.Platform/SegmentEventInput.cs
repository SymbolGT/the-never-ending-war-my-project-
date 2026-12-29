using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000B6")]
public class SegmentEventInput
{
	[JsonProperty("seg_id")]
	[Preserve]
	[Token(Token = "0x40001EF")]
	[FieldOffset(Offset = "0x10")]
	public string SegId;

	[JsonProperty("timestamp")]
	[Preserve]
	[Token(Token = "0x40001F0")]
	[FieldOffset(Offset = "0x18")]
	public long Timestamp;

	[JsonProperty("seq_num")]
	[Preserve]
	[Token(Token = "0x40001F1")]
	[FieldOffset(Offset = "0x20")]
	public long SeqNum;

	[JsonProperty("seg_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<SegmentType>))]
	[Preserve]
	[Token(Token = "0x40001F2")]
	[FieldOffset(Offset = "0x28")]
	public SegmentType SegType;

	[JsonProperty("match_id")]
	[Preserve]
	[Token(Token = "0x40001F3")]
	[FieldOffset(Offset = "0x30")]
	public string MatchId;

	[JsonProperty("event_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<SegmentEventType>))]
	[Preserve]
	[Token(Token = "0x40001F4")]
	[FieldOffset(Offset = "0x38")]
	public SegmentEventType EventType;

	[JsonProperty("position")]
	[Preserve]
	[Token(Token = "0x40001F5")]
	[FieldOffset(Offset = "0x40")]
	public PositionInput Position;

	[JsonProperty("settings")]
	[Preserve]
	[Token(Token = "0x40001F6")]
	[FieldOffset(Offset = "0x48")]
	public SegmentSettingsInput Settings;

	[JsonProperty("duration_s")]
	[Preserve]
	[Token(Token = "0x40001F7")]
	[FieldOffset(Offset = "0x50")]
	public float DurationS;

	[JsonProperty("seg_name")]
	[Preserve]
	[Token(Token = "0x40001F8")]
	[FieldOffset(Offset = "0x58")]
	public string SegName;

	[Token(Token = "0x6000285")]
	[Address(RVA = "0x2F7CBDC", Offset = "0x2F78BDC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000286")]
	[Address(RVA = "0x2F7CC38", Offset = "0x2F78C38", Length = "0x8")]
	public SegmentEventInput()
	{
	}

	[Preserve]
	[Token(Token = "0x6000287")]
	[Address(RVA = "0x2F7CC40", Offset = "0x2F78C40", Length = "0x8")]
	public void SetSegId(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x6000288")]
	[Address(RVA = "0x2F7CC48", Offset = "0x2F78C48", Length = "0x8")]
	public void SetTimestamp(long value)
	{
		Timestamp = value;
	}

	[Preserve]
	[Token(Token = "0x6000289")]
	[Address(RVA = "0x2F7CC50", Offset = "0x2F78C50", Length = "0x8")]
	public void SetSeqNum(long value)
	{
		SeqNum = value;
	}

	[Preserve]
	[Token(Token = "0x600028A")]
	[Address(RVA = "0x2F7CC58", Offset = "0x2F78C58", Length = "0x8")]
	public void SetSegType(SegmentType value)
	{
		SegType = value;
	}

	[Preserve]
	[Token(Token = "0x600028B")]
	[Address(RVA = "0x2F7CC60", Offset = "0x2F78C60", Length = "0x8")]
	public void SetMatchId(string value)
	{
		object obj = this + 48;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x600028C")]
	[Address(RVA = "0x2F7CC68", Offset = "0x2F78C68", Length = "0x8")]
	public void SetEventType(SegmentEventType value)
	{
		EventType = value;
	}

	[Preserve]
	[Token(Token = "0x600028D")]
	[Address(RVA = "0x2F7CC70", Offset = "0x2F78C70", Length = "0x8")]
	public void SetPosition(PositionInput value)
	{
		object obj = this + 64;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x600028E")]
	[Address(RVA = "0x2F7CC78", Offset = "0x2F78C78", Length = "0x8")]
	public void SetSettings(SegmentSettingsInput value)
	{
		object obj = this + 72;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x600028F")]
	[Address(RVA = "0x2F7CC80", Offset = "0x2F78C80", Length = "0x8")]
	public void SetDurationS(float value)
	{
		DurationS = value;
	}

	[Preserve]
	[Token(Token = "0x6000290")]
	[Address(RVA = "0x2F7CC88", Offset = "0x2F78C88", Length = "0x8")]
	public void SetSegName(string value)
	{
		object obj = this + 88;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000291")]
	[Address(RVA = "0x2F7CC90", Offset = "0x2F78C90", Length = "0x14")]
	~SegmentEventInput()
	{
		base.Finalize();
	}
}
