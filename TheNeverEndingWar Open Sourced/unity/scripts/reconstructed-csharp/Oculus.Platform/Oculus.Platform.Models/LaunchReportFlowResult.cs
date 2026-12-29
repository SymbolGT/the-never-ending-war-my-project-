using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x20000FD")]
public class LaunchReportFlowResult
{
	[JsonProperty("did_cancel")]
	[Preserve]
	[Token(Token = "0x17000029")]
	[field: Token(Token = "0x40002F4")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidCancel
	{
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x2F94270", Offset = "0x2F90270", Length = "0x8")]
		get;
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x2F94278", Offset = "0x2F90278", Length = "0x8")]
		set;
	}

	[JsonProperty("user_report_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700002A")]
	[field: Token(Token = "0x40002F5")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong UserReportId
	{
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x2F94280", Offset = "0x2F90280", Length = "0x8")]
		get;
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x2F94288", Offset = "0x2F90288", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003BC")]
	[Address(RVA = "0x2F94290", Offset = "0x2F90290", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003BD")]
	[Address(RVA = "0x2F942EC", Offset = "0x2F902EC", Length = "0x8")]
	public LaunchReportFlowResult()
	{
	}
}
