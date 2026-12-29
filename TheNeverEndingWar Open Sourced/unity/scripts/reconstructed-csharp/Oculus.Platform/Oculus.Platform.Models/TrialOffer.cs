using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012D")]
public class TrialOffer
{
	[JsonProperty("max_term_count")]
	[Preserve]
	[Token(Token = "0x170000BE")]
	[field: Token(Token = "0x400038B")]
	[field: FieldOffset(Offset = "0x10")]
	public int MaxTermCount
	{
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x2F95D54", Offset = "0x2F91D54", Length = "0x8")]
		get;
		[Token(Token = "0x6000538")]
		[Address(RVA = "0x2F95D5C", Offset = "0x2F91D5C", Length = "0x8")]
		set;
	}

	[JsonProperty("price")]
	[Preserve]
	[Token(Token = "0x170000BF")]
	[field: Token(Token = "0x400038C")]
	[field: FieldOffset(Offset = "0x18")]
	public Price Price
	{
		[Token(Token = "0x6000539")]
		[Address(RVA = "0x2F95D64", Offset = "0x2F91D64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x2F95D6C", Offset = "0x2F91D6C", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("trial_term")]
	[JsonConverter(typeof(EnumDescriptionConverter<OfferTerm>))]
	[Preserve]
	[Token(Token = "0x170000C0")]
	[field: Token(Token = "0x400038D")]
	[field: FieldOffset(Offset = "0x20")]
	public OfferTerm TrialTerm
	{
		[Token(Token = "0x600053B")]
		[Address(RVA = "0x2F95D74", Offset = "0x2F91D74", Length = "0x8")]
		get;
		[Token(Token = "0x600053C")]
		[Address(RVA = "0x2F95D7C", Offset = "0x2F91D7C", Length = "0x8")]
		set;
	}

	[JsonProperty("trial_type")]
	[JsonConverter(typeof(EnumDescriptionConverter<OfferType>))]
	[Preserve]
	[Token(Token = "0x170000C1")]
	[field: Token(Token = "0x400038E")]
	[field: FieldOffset(Offset = "0x24")]
	public OfferType TrialType
	{
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x2F95D84", Offset = "0x2F91D84", Length = "0x8")]
		get;
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x2F95D8C", Offset = "0x2F91D8C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600053F")]
	[Address(RVA = "0x2F95D94", Offset = "0x2F91D94", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000540")]
	[Address(RVA = "0x2F95DF0", Offset = "0x2F91DF0", Length = "0x8")]
	public TrialOffer()
	{
	}
}
