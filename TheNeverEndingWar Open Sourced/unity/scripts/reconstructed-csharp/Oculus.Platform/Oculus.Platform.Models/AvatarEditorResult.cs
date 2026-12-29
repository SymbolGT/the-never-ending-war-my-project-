using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000110")]
public class AvatarEditorResult
{
	[JsonProperty("request_sent")]
	[Preserve]
	[Token(Token = "0x1700006B")]
	[field: Token(Token = "0x4000336")]
	[field: FieldOffset(Offset = "0x10")]
	public bool RequestSent
	{
		[Token(Token = "0x600045E")]
		[Address(RVA = "0x2F94D8C", Offset = "0x2F90D8C", Length = "0x8")]
		get;
		[Token(Token = "0x600045F")]
		[Address(RVA = "0x2F94D94", Offset = "0x2F90D94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x2F94D9C", Offset = "0x2F90D9C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x2F94DF8", Offset = "0x2F90DF8", Length = "0x8")]
	public AvatarEditorResult()
	{
	}
}
