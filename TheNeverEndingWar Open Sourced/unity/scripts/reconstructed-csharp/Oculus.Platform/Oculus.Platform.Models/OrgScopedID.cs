using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000157")]
public class OrgScopedID
{
	[JsonProperty("org_scoped_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700012A")]
	[field: Token(Token = "0x40003F9")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong ID
	{
		[Token(Token = "0x600065E")]
		[Address(RVA = "0x2F97570", Offset = "0x2F93570", Length = "0x8")]
		get;
		[Token(Token = "0x600065F")]
		[Address(RVA = "0x2F97578", Offset = "0x2F93578", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000660")]
	[Address(RVA = "0x2F97580", Offset = "0x2F93580", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000661")]
	[Address(RVA = "0x2F975DC", Offset = "0x2F935DC", Length = "0x8")]
	public OrgScopedID()
	{
	}
}
