using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000129")]
public class Purchase
{
	[JsonProperty("developer_payload")]
	[Preserve]
	[Token(Token = "0x170000AF")]
	[field: Token(Token = "0x400037C")]
	[field: FieldOffset(Offset = "0x10")]
	public string DeveloperPayload
	{
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x2F95AE8", Offset = "0x2F91AE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x2F95AF0", Offset = "0x2F91AF0", Length = "0x8")]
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
	[Token(Token = "0x170000B0")]
	[field: Token(Token = "0x400037D")]
	[field: FieldOffset(Offset = "0x18")]
	public DateTime? ExpirationTime
	{
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x2F95AF8", Offset = "0x2F91AF8", Length = "0xC")]
		get;
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x2F95B04", Offset = "0x2F91B04", Length = "0x8")]
		set;
	}

	[JsonProperty("grant_time")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x170000B1")]
	[field: Token(Token = "0x400037E")]
	[field: FieldOffset(Offset = "0x28")]
	public DateTime GrantTime
	{
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x2F95B0C", Offset = "0x2F91B0C", Length = "0x8")]
		get;
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x2F95B14", Offset = "0x2F91B14", Length = "0x8")]
		set;
	}

	[JsonProperty("id")]
	[Preserve]
	[Token(Token = "0x170000B2")]
	[field: Token(Token = "0x400037F")]
	[field: FieldOffset(Offset = "0x30")]
	public string ID
	{
		[Token(Token = "0x6000518")]
		[Address(RVA = "0x2F95B1C", Offset = "0x2F91B1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x2F95B24", Offset = "0x2F91B24", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("reporting_id")]
	[Preserve]
	[Token(Token = "0x170000B3")]
	[field: Token(Token = "0x4000380")]
	[field: FieldOffset(Offset = "0x38")]
	public string ReportingId
	{
		[Token(Token = "0x600051A")]
		[Address(RVA = "0x2F95B2C", Offset = "0x2F91B2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x2F95B34", Offset = "0x2F91B34", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("sku")]
	[Preserve]
	[Token(Token = "0x170000B4")]
	[field: Token(Token = "0x4000381")]
	[field: FieldOffset(Offset = "0x40")]
	public string Sku
	{
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x2F95B3C", Offset = "0x2F91B3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600051D")]
		[Address(RVA = "0x2F95B44", Offset = "0x2F91B44", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("type")]
	[Preserve]
	[Token(Token = "0x170000B5")]
	[field: Token(Token = "0x4000382")]
	[field: FieldOffset(Offset = "0x48")]
	public ProductType Type
	{
		[Token(Token = "0x600051E")]
		[Address(RVA = "0x2F95B4C", Offset = "0x2F91B4C", Length = "0x8")]
		get;
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x2F95B54", Offset = "0x2F91B54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000520")]
	[Address(RVA = "0x2F95B5C", Offset = "0x2F91B5C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000521")]
	[Address(RVA = "0x2F95BB8", Offset = "0x2F91BB8", Length = "0x8")]
	public Purchase()
	{
	}
}
