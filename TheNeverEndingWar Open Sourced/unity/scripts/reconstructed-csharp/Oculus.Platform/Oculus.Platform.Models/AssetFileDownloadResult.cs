using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010D")]
public class AssetFileDownloadResult
{
	[JsonProperty("asset_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000060")]
	[field: Token(Token = "0x400032B")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong AssetId
	{
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x2F94BB0", Offset = "0x2F90BB0", Length = "0x8")]
		get;
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x2F94BB8", Offset = "0x2F90BB8", Length = "0x8")]
		set;
	}

	[JsonProperty("filepath")]
	[Preserve]
	[Token(Token = "0x17000061")]
	[field: Token(Token = "0x400032C")]
	[field: FieldOffset(Offset = "0x18")]
	public string Filepath
	{
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x2F94BC0", Offset = "0x2F90BC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x2F94BC8", Offset = "0x2F90BC8", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x17000062")]
	[field: Token(Token = "0x400032D")]
	[field: FieldOffset(Offset = "0x20")]
	public string Name
	{
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x2F94BD0", Offset = "0x2F90BD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000447")]
		[Address(RVA = "0x2F94BD8", Offset = "0x2F90BD8", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x2F94BE0", Offset = "0x2F90BE0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000449")]
	[Address(RVA = "0x2F94C3C", Offset = "0x2F90C3C", Length = "0x8")]
	public AssetFileDownloadResult()
	{
	}
}
