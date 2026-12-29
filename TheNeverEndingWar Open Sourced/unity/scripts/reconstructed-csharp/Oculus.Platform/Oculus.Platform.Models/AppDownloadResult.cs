using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000104")]
public class AppDownloadResult
{
	[JsonProperty("installResult")]
	[JsonConverter(typeof(EnumDescriptionConverter<AppInstallResult>))]
	[Preserve]
	[Token(Token = "0x17000039")]
	[field: Token(Token = "0x4000304")]
	[field: FieldOffset(Offset = "0x10")]
	public AppInstallResult AppInstallResult
	{
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x2F945F4", Offset = "0x2F905F4", Length = "0x8")]
		get;
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x2F945FC", Offset = "0x2F905FC", Length = "0x8")]
		set;
	}

	[JsonProperty("timestamp")]
	[Preserve]
	[Token(Token = "0x1700003A")]
	[field: Token(Token = "0x4000305")]
	[field: FieldOffset(Offset = "0x18")]
	public long Timestamp
	{
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x2F94604", Offset = "0x2F90604", Length = "0x8")]
		get;
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x2F9460C", Offset = "0x2F9060C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x2F94614", Offset = "0x2F90614", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x2F94670", Offset = "0x2F90670", Length = "0x8")]
	public AppDownloadResult()
	{
	}
}
