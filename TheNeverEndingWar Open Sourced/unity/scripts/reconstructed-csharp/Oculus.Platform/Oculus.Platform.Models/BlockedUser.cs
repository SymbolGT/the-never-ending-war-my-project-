using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014F")]
public class BlockedUser
{
	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000116")]
	[field: Token(Token = "0x40003E5")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong Id
	{
		[Token(Token = "0x6000628")]
		[Address(RVA = "0x2F97148", Offset = "0x2F93148", Length = "0x8")]
		get;
		[Token(Token = "0x6000629")]
		[Address(RVA = "0x2F97150", Offset = "0x2F93150", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x2F97158", Offset = "0x2F93158", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x2F971B4", Offset = "0x2F931B4", Length = "0x8")]
	public BlockedUser()
	{
	}
}
