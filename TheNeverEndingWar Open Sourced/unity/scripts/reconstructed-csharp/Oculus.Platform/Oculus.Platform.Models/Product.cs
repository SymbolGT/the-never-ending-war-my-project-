using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000127")]
public class Product
{
	[JsonProperty("billing_plans")]
	[Preserve]
	[Token(Token = "0x170000A4")]
	[field: Token(Token = "0x4000371")]
	[field: FieldOffset(Offset = "0x10")]
	public BillingPlanList BillingPlansOptional
	{
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x2F9598C", Offset = "0x2F9198C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x2F95994", Offset = "0x2F91994", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("content_rating")]
	[Preserve]
	[Token(Token = "0x170000A5")]
	[field: Token(Token = "0x4000372")]
	[field: FieldOffset(Offset = "0x18")]
	public ContentRating ContentRatingOptional
	{
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x2F9599C", Offset = "0x2F9199C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004FC")]
		[Address(RVA = "0x2F959A4", Offset = "0x2F919A4", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("cover_url")]
	[Preserve]
	[Token(Token = "0x170000A6")]
	[field: Token(Token = "0x4000373")]
	[field: FieldOffset(Offset = "0x20")]
	public string CoverUrl
	{
		[Token(Token = "0x60004FD")]
		[Address(RVA = "0x2F959AC", Offset = "0x2F919AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004FE")]
		[Address(RVA = "0x2F959B4", Offset = "0x2F919B4", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("description")]
	[Preserve]
	[Token(Token = "0x170000A7")]
	[field: Token(Token = "0x4000374")]
	[field: FieldOffset(Offset = "0x28")]
	public string Description
	{
		[Token(Token = "0x60004FF")]
		[Address(RVA = "0x2F959BC", Offset = "0x2F919BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000500")]
		[Address(RVA = "0x2F959C4", Offset = "0x2F919C4", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("formatted_price")]
	[Preserve]
	[Token(Token = "0x170000A8")]
	[field: Token(Token = "0x4000375")]
	[field: FieldOffset(Offset = "0x30")]
	public string FormattedPrice
	{
		[Token(Token = "0x6000501")]
		[Address(RVA = "0x2F959CC", Offset = "0x2F919CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000502")]
		[Address(RVA = "0x2F959D4", Offset = "0x2F919D4", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("icon_url")]
	[Preserve]
	[Token(Token = "0x170000A9")]
	[field: Token(Token = "0x4000376")]
	[field: FieldOffset(Offset = "0x38")]
	public string IconUrl
	{
		[Token(Token = "0x6000503")]
		[Address(RVA = "0x2F959DC", Offset = "0x2F919DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000504")]
		[Address(RVA = "0x2F959E4", Offset = "0x2F919E4", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("name")]
	[Preserve]
	[Token(Token = "0x170000AA")]
	[field: Token(Token = "0x4000377")]
	[field: FieldOffset(Offset = "0x40")]
	public string Name
	{
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x2F959EC", Offset = "0x2F919EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x2F959F4", Offset = "0x2F919F4", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("price")]
	[Preserve]
	[Token(Token = "0x170000AB")]
	[field: Token(Token = "0x4000378")]
	[field: FieldOffset(Offset = "0x48")]
	public Price Price
	{
		[Token(Token = "0x6000507")]
		[Address(RVA = "0x2F959FC", Offset = "0x2F919FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000508")]
		[Address(RVA = "0x2F95A04", Offset = "0x2F91A04", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("short_description")]
	[Preserve]
	[Token(Token = "0x170000AC")]
	[field: Token(Token = "0x4000379")]
	[field: FieldOffset(Offset = "0x50")]
	public string ShortDescription
	{
		[Token(Token = "0x6000509")]
		[Address(RVA = "0x2F95A0C", Offset = "0x2F91A0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600050A")]
		[Address(RVA = "0x2F95A14", Offset = "0x2F91A14", Length = "0x8")]
		set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("sku")]
	[Preserve]
	[Token(Token = "0x170000AD")]
	[field: Token(Token = "0x400037A")]
	[field: FieldOffset(Offset = "0x58")]
	public string Sku
	{
		[Token(Token = "0x600050B")]
		[Address(RVA = "0x2F95A1C", Offset = "0x2F91A1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x2F95A24", Offset = "0x2F91A24", Length = "0x8")]
		set
		{
			object obj = this + 88;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("type")]
	[JsonConverter(typeof(EnumDescriptionConverter<ProductType>))]
	[Preserve]
	[Token(Token = "0x170000AE")]
	[field: Token(Token = "0x400037B")]
	[field: FieldOffset(Offset = "0x60")]
	public ProductType Type
	{
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x2F95A2C", Offset = "0x2F91A2C", Length = "0x8")]
		get;
		[Token(Token = "0x600050E")]
		[Address(RVA = "0x2F95A34", Offset = "0x2F91A34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x2F95A3C", Offset = "0x2F91A3C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x2F95A98", Offset = "0x2F91A98", Length = "0x8")]
	public Product()
	{
	}
}
