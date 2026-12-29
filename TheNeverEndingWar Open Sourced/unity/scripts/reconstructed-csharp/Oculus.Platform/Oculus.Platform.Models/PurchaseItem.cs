using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012B")]
public class PurchaseItem
{
	[JsonProperty("sku")]
	[Preserve]
	[Token(Token = "0x170000B6")]
	[field: Token(Token = "0x4000383")]
	[field: FieldOffset(Offset = "0x10")]
	public string Sku
	{
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x2F95C08", Offset = "0x2F91C08", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000524")]
		[Address(RVA = "0x2F95C10", Offset = "0x2F91C10", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("type")]
	[Preserve]
	[Token(Token = "0x170000B7")]
	[field: Token(Token = "0x4000384")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductType Type
	{
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x2F95C18", Offset = "0x2F91C18", Length = "0x8")]
		get;
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x2F95C20", Offset = "0x2F91C20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000527")]
	[Address(RVA = "0x2F95C28", Offset = "0x2F91C28", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x2F95C84", Offset = "0x2F91C84", Length = "0x8")]
	public PurchaseItem()
	{
	}
}
