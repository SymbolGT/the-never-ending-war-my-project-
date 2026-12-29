using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012C")]
public class PurchaseV0
{
	[JsonProperty("developer_payload")]
	[Preserve]
	[Token(Token = "0x170000B8")]
	[field: Token(Token = "0x4000385")]
	[field: FieldOffset(Offset = "0x10")]
	public string DeveloperPayload
	{
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x2F95C8C", Offset = "0x2F91C8C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600052A")]
		[Address(RVA = "0x2F95C94", Offset = "0x2F91C94", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("expiration_time")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x170000B9")]
	[field: Token(Token = "0x4000386")]
	[field: FieldOffset(Offset = "0x18")]
	public DateTime? ExpirationTime
	{
		[Token(Token = "0x600052B")]
		[Address(RVA = "0x2F95C9C", Offset = "0x2F91C9C", Length = "0xC")]
		get;
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x2F95CA8", Offset = "0x2F91CA8", Length = "0x8")]
		set;
	}

	[JsonProperty("grant_time")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x170000BA")]
	[field: Token(Token = "0x4000387")]
	[field: FieldOffset(Offset = "0x28")]
	public DateTime GrantTime
	{
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x2F95CB0", Offset = "0x2F91CB0", Length = "0x8")]
		get;
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x2F95CB8", Offset = "0x2F91CB8", Length = "0x8")]
		set;
	}

	[JsonProperty("id")]
	[Preserve]
	[Token(Token = "0x170000BB")]
	[field: Token(Token = "0x4000388")]
	[field: FieldOffset(Offset = "0x30")]
	public string PurchaseId
	{
		[Token(Token = "0x600052F")]
		[Address(RVA = "0x2F95CC0", Offset = "0x2F91CC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000530")]
		[Address(RVA = "0x2F95CC8", Offset = "0x2F91CC8", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("reporting_id")]
	[Preserve]
	[Token(Token = "0x170000BC")]
	[field: Token(Token = "0x4000389")]
	[field: FieldOffset(Offset = "0x38")]
	public string ReportingId
	{
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x2F95CD0", Offset = "0x2F91CD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x2F95CD8", Offset = "0x2F91CD8", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("item")]
	[Preserve]
	[Token(Token = "0x170000BD")]
	[field: Token(Token = "0x400038A")]
	[field: FieldOffset(Offset = "0x40")]
	public PurchaseItem Item
	{
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x2F95CE0", Offset = "0x2F91CE0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x2F95CE8", Offset = "0x2F91CE8", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x2F95CF0", Offset = "0x2F91CF0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x2F95D4C", Offset = "0x2F91D4C", Length = "0x8")]
	public PurchaseV0()
	{
	}
}
