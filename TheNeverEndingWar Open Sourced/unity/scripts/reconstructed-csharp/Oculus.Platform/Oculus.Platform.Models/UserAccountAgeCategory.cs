using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014D")]
public class UserAccountAgeCategory
{
	[JsonProperty("age_category")]
	[JsonConverter(typeof(EnumDescriptionConverter<AccountAgeCategory>))]
	[Preserve]
	[Token(Token = "0x17000113")]
	[field: Token(Token = "0x40003E2")]
	[field: FieldOffset(Offset = "0x10")]
	public AccountAgeCategory AgeCategory
	{
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x2F97050", Offset = "0x2F93050", Length = "0x8")]
		get;
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x2F97058", Offset = "0x2F93058", Length = "0x8")]
		set;
	}

	[JsonProperty("detailed_age_category")]
	[JsonConverter(typeof(EnumDescriptionConverter<DetailedAgeCategory>))]
	[Preserve]
	[Token(Token = "0x17000114")]
	[field: Token(Token = "0x40003E3")]
	[field: FieldOffset(Offset = "0x14")]
	public DetailedAgeCategory DetailedAgeCategory
	{
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x2F97060", Offset = "0x2F93060", Length = "0x8")]
		get;
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x2F97068", Offset = "0x2F93068", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000622")]
	[Address(RVA = "0x2F97070", Offset = "0x2F93070", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000623")]
	[Address(RVA = "0x2F970CC", Offset = "0x2F930CC", Length = "0x8")]
	public UserAccountAgeCategory()
	{
	}
}
