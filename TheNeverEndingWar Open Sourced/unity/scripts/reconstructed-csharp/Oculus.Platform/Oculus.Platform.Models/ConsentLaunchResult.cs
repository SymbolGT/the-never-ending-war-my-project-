using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000115")]
public class ConsentLaunchResult
{
	[JsonProperty("outcome")]
	[JsonConverter(typeof(EnumDescriptionConverter<ConsentLaunchOutcome>))]
	[Preserve]
	[Token(Token = "0x1700007D")]
	[field: Token(Token = "0x4000348")]
	[field: FieldOffset(Offset = "0x10")]
	public ConsentLaunchOutcome Outcome
	{
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x2F95068", Offset = "0x2F91068", Length = "0x8")]
		get;
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x2F95070", Offset = "0x2F91070", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600048C")]
	[Address(RVA = "0x2F95078", Offset = "0x2F91078", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600048D")]
	[Address(RVA = "0x2F950D4", Offset = "0x2F910D4", Length = "0x8")]
	public ConsentLaunchResult()
	{
	}
}
