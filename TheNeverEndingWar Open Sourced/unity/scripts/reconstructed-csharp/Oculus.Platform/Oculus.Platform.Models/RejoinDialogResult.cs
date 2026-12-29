using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011F")]
public class RejoinDialogResult
{
	[JsonProperty("rejoin_selected")]
	[Preserve]
	[Token(Token = "0x17000095")]
	[field: Token(Token = "0x4000360")]
	[field: FieldOffset(Offset = "0x10")]
	public bool RejoinSelected
	{
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x2F95598", Offset = "0x2F91598", Length = "0x8")]
		get;
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x2F955A0", Offset = "0x2F915A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x2F955A8", Offset = "0x2F915A8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x2F95604", Offset = "0x2F91604", Length = "0x8")]
	public RejoinDialogResult()
	{
	}
}
