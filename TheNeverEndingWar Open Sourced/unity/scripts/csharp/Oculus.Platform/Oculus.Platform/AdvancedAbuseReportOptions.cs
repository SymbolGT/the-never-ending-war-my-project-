using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000082")]
public class AdvancedAbuseReportOptions
{
	[JsonProperty("developer_defined_context")]
	[Preserve]
	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<string, string> DeveloperDefinedContext;

	[JsonProperty("object_type")]
	[Preserve]
	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x18")]
	public string ObjectType;

	[JsonProperty("report_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AbuseReportType>))]
	[Preserve]
	[Token(Token = "0x40000EC")]
	[FieldOffset(Offset = "0x20")]
	public AbuseReportType ReportType;

	[JsonProperty("suggested_users")]
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[Preserve]
	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x28")]
	public ulong[] SuggestedUsers;

	[JsonProperty("video_mode")]
	[JsonConverter(typeof(EnumDescriptionConverter<AbuseReportVideoMode>))]
	[Preserve]
	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x30")]
	public AbuseReportVideoMode VideoMode;

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x2F697BC", Offset = "0x2F657BC", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x600018D")]
	[Address(RVA = "0x2F69818", Offset = "0x2F65818", Length = "0x58")]
	public AdvancedAbuseReportOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x600018E")]
	[Address(RVA = "0x2F69870", Offset = "0x2F65870", Length = "0x8")]
	public void SetDeveloperDefinedContext(Dictionary<string, string> value)
	{
	}

	[Preserve]
	[Token(Token = "0x600018F")]
	[Address(RVA = "0x2F69878", Offset = "0x2F65878", Length = "0xBC")]
	public void SetDeveloperDefinedContext(string key, string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000190")]
	[Address(RVA = "0x2F69934", Offset = "0x2F65934", Length = "0xC")]
	public void ClearDeveloperDefinedContext()
	{
	}

	[Preserve]
	[Token(Token = "0x6000191")]
	[Address(RVA = "0x2F69940", Offset = "0x2F65940", Length = "0x8")]
	public void SetObjectType(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000192")]
	[Address(RVA = "0x2F69948", Offset = "0x2F65948", Length = "0x8")]
	public void SetReportType(AbuseReportType value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000193")]
	[Address(RVA = "0x2F69950", Offset = "0x2F65950", Length = "0x8")]
	public void SetSuggestedUsers(ulong[] value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000194")]
	[Address(RVA = "0x2F69958", Offset = "0x2F65958", Length = "0x154")]
	public void AddSuggestedUser(ulong userID)
	{
	}

	[Preserve]
	[Token(Token = "0x6000195")]
	[Address(RVA = "0x2F69AAC", Offset = "0x2F65AAC", Length = "0xC")]
	public void ClearSuggestedUsers()
	{
	}

	[Preserve]
	[Token(Token = "0x6000196")]
	[Address(RVA = "0x2F69AB8", Offset = "0x2F65AB8", Length = "0x8")]
	public void SetVideoMode(AbuseReportVideoMode value)
	{
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x2F69AC0", Offset = "0x2F65AC0", Length = "0x14")]
	~AdvancedAbuseReportOptions()
	{
	}
}
