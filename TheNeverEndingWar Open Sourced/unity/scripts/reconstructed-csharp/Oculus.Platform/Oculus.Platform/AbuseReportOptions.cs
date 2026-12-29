using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000081")]
public class AbuseReportOptions
{
	[JsonProperty("prevent_people_chooser")]
	[Preserve]
	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x10")]
	public bool PreventPeopleChooser;

	[JsonProperty("report_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<AbuseReportType>))]
	[Preserve]
	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x14")]
	public AbuseReportType ReportType;

	[Token(Token = "0x6000187")]
	[Address(RVA = "0x2F69734", Offset = "0x2F65734", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000188")]
	[Address(RVA = "0x2F69790", Offset = "0x2F65790", Length = "0x8")]
	public AbuseReportOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000189")]
	[Address(RVA = "0x2F69798", Offset = "0x2F65798", Length = "0x8")]
	public void SetPreventPeopleChooser(bool value)
	{
		PreventPeopleChooser = value;
	}

	[Preserve]
	[Token(Token = "0x600018A")]
	[Address(RVA = "0x2F697A0", Offset = "0x2F657A0", Length = "0x8")]
	public void SetReportType(AbuseReportType value)
	{
		ReportType = value;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x2F697A8", Offset = "0x2F657A8", Length = "0x14")]
	~AbuseReportOptions()
	{
		base.Finalize();
	}
}
