using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010E")]
public class AssetFileDownloadUpdate
{
	[JsonProperty("asset_file_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000063")]
	[field: Token(Token = "0x400032E")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong AssetFileId
	{
		[Token(Token = "0x600044A")]
		[Address(RVA = "0x2F94C44", Offset = "0x2F90C44", Length = "0x8")]
		get;
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x2F94C4C", Offset = "0x2F90C4C", Length = "0x8")]
		set;
	}

	[JsonProperty("asset_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000064")]
	[field: Token(Token = "0x400032F")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong AssetId
	{
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x2F94C54", Offset = "0x2F90C54", Length = "0x8")]
		get;
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x2F94C5C", Offset = "0x2F90C5C", Length = "0x8")]
		set;
	}

	[JsonProperty("bytes_total")]
	[Preserve]
	[Token(Token = "0x17000065")]
	[field: Token(Token = "0x4000330")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong BytesTotal
	{
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x2F94C64", Offset = "0x2F90C64", Length = "0x8")]
		get;
		[Token(Token = "0x600044F")]
		[Address(RVA = "0x2F94C6C", Offset = "0x2F90C6C", Length = "0x8")]
		set;
	}

	[JsonProperty("bytes_transferred")]
	[Preserve]
	[Token(Token = "0x17000066")]
	[field: Token(Token = "0x4000331")]
	[field: FieldOffset(Offset = "0x28")]
	public long BytesTransferred
	{
		[Token(Token = "0x6000450")]
		[Address(RVA = "0x2F94C74", Offset = "0x2F90C74", Length = "0x8")]
		get;
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x2F94C7C", Offset = "0x2F90C7C", Length = "0x8")]
		set;
	}

	[JsonProperty("completed")]
	[Preserve]
	[Token(Token = "0x17000067")]
	[field: Token(Token = "0x4000332")]
	[field: FieldOffset(Offset = "0x30")]
	public bool Completed
	{
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x2F94C84", Offset = "0x2F90C84", Length = "0x8")]
		get;
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x2F94C8C", Offset = "0x2F90C8C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000454")]
	[Address(RVA = "0x2F94C94", Offset = "0x2F90C94", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x2F94CF0", Offset = "0x2F90CF0", Length = "0x8")]
	public AssetFileDownloadUpdate()
	{
	}
}
