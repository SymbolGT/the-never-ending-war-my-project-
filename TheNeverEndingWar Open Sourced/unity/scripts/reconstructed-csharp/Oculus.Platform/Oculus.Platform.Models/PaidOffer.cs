using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000125")]
public class PaidOffer
{
	[JsonProperty("price")]
	[Preserve]
	[Token(Token = "0x1700009F")]
	[field: Token(Token = "0x400036C")]
	[field: FieldOffset(Offset = "0x10")]
	public Price Price
	{
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x2F95874", Offset = "0x2F91874", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x2F9587C", Offset = "0x2F9187C", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("subscription_term")]
	[JsonConverter(typeof(EnumDescriptionConverter<OfferTerm>))]
	[Preserve]
	[Token(Token = "0x170000A0")]
	[field: Token(Token = "0x400036D")]
	[field: FieldOffset(Offset = "0x18")]
	public OfferTerm SubscriptionTerm
	{
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x2F95884", Offset = "0x2F91884", Length = "0x8")]
		get;
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x2F9588C", Offset = "0x2F9188C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x2F95894", Offset = "0x2F91894", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x2F958F0", Offset = "0x2F918F0", Length = "0x8")]
	public PaidOffer()
	{
	}
}
