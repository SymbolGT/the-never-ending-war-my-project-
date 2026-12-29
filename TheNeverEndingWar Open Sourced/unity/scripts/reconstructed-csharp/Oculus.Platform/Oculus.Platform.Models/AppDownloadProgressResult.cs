using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000103")]
public class AppDownloadProgressResult
{
	[JsonProperty("downloadSizeBytes")]
	[Preserve]
	[Token(Token = "0x17000036")]
	[field: Token(Token = "0x4000301")]
	[field: FieldOffset(Offset = "0x10")]
	public long DownloadBytes
	{
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0x2F94560", Offset = "0x2F90560", Length = "0x8")]
		get;
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0x2F94568", Offset = "0x2F90568", Length = "0x8")]
		set;
	}

	[JsonProperty("downloadedSizeBytes")]
	[Preserve]
	[Token(Token = "0x17000037")]
	[field: Token(Token = "0x4000302")]
	[field: FieldOffset(Offset = "0x18")]
	public long DownloadedBytes
	{
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x2F94570", Offset = "0x2F90570", Length = "0x8")]
		get;
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x2F94578", Offset = "0x2F90578", Length = "0x8")]
		set;
	}

	[JsonProperty("statusCode")]
	[JsonConverter(typeof(EnumDescriptionConverter<AppStatus>))]
	[Preserve]
	[Token(Token = "0x17000038")]
	[field: Token(Token = "0x4000303")]
	[field: FieldOffset(Offset = "0x20")]
	public AppStatus StatusCode
	{
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x2F94580", Offset = "0x2F90580", Length = "0x8")]
		get;
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x2F94588", Offset = "0x2F90588", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003E2")]
	[Address(RVA = "0x2F94590", Offset = "0x2F90590", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60003E3")]
	[Address(RVA = "0x2F945EC", Offset = "0x2F905EC", Length = "0x8")]
	public AppDownloadProgressResult()
	{
	}
}
