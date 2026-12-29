using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010C")]
public class AssetFileDownloadCancelResult
{
	[JsonProperty("asset_file_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700005B")]
	[field: Token(Token = "0x4000326")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong AssetFileId
	{
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x2F94AFC", Offset = "0x2F90AFC", Length = "0x8")]
		get;
		[Token(Token = "0x6000437")]
		[Address(RVA = "0x2F94B04", Offset = "0x2F90B04", Length = "0x8")]
		set;
	}

	[JsonProperty("asset_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700005C")]
	[field: Token(Token = "0x4000327")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong AssetId
	{
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x2F94B0C", Offset = "0x2F90B0C", Length = "0x8")]
		get;
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x2F94B14", Offset = "0x2F90B14", Length = "0x8")]
		set;
	}

	[JsonProperty("filepath")]
	[Preserve]
	[Token(Token = "0x1700005D")]
	[field: Token(Token = "0x4000328")]
	[field: FieldOffset(Offset = "0x20")]
	public string Filepath
	{
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x2F94B1C", Offset = "0x2F90B1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x2F94B24", Offset = "0x2F90B24", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("success")]
	[Preserve]
	[Token(Token = "0x1700005E")]
	[field: Token(Token = "0x4000329")]
	[field: FieldOffset(Offset = "0x28")]
	public bool Success
	{
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x2F94B2C", Offset = "0x2F90B2C", Length = "0x8")]
		get;
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x2F94B34", Offset = "0x2F90B34", Length = "0x8")]
		set;
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x1700005F")]
	[field: Token(Token = "0x400032A")]
	[field: FieldOffset(Offset = "0x30")]
	public string Name
	{
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x2F94B3C", Offset = "0x2F90B3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x2F94B44", Offset = "0x2F90B44", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x2F94B4C", Offset = "0x2F90B4C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000441")]
	[Address(RVA = "0x2F94BA8", Offset = "0x2F90BA8", Length = "0x8")]
	public AssetFileDownloadCancelResult()
	{
	}
}
