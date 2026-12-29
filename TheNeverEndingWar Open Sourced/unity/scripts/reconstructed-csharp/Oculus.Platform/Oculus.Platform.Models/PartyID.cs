using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000149")]
public class PartyID
{
	[JsonProperty("party_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000109")]
	[field: Token(Token = "0x40003D8")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong ID
	{
		[Token(Token = "0x6000602")]
		[Address(RVA = "0x2F96E20", Offset = "0x2F92E20", Length = "0x8")]
		get;
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x2F96E28", Offset = "0x2F92E28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000604")]
	[Address(RVA = "0x2F96E30", Offset = "0x2F92E30", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000605")]
	[Address(RVA = "0x2F96E8C", Offset = "0x2F92E8C", Length = "0x8")]
	public PartyID()
	{
	}
}
