using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000122")]
public class BillingPlan
{
	[JsonProperty("paid_offer")]
	[Preserve]
	[Token(Token = "0x1700009A")]
	[field: Token(Token = "0x4000365")]
	[field: FieldOffset(Offset = "0x10")]
	public PaidOffer PaidOffer
	{
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x2F95714", Offset = "0x2F91714", Length = "0x8")]
		get;
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x2F9571C", Offset = "0x2F9171C", Length = "0x8")]
		set;
	}

	[JsonProperty("trial_offers")]
	[Preserve]
	[Token(Token = "0x1700009B")]
	[field: Token(Token = "0x4000366")]
	[field: FieldOffset(Offset = "0x18")]
	public TrialOfferList TrialOffersOptional
	{
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x2F95724", Offset = "0x2F91724", Length = "0x8")]
		get;
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x2F9572C", Offset = "0x2F9172C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x2F95734", Offset = "0x2F91734", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x60004E1")]
	[Address(RVA = "0x2F95790", Offset = "0x2F91790", Length = "0x8")]
	public BillingPlan()
	{
	}
}
