using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015E")]
public class UserProof
{
	[JsonProperty("nonce")]
	[Preserve]
	[Token(Token = "0x1700013D")]
	[field: Token(Token = "0x400040C")]
	[field: FieldOffset(Offset = "0x10")]
	public string Value
	{
		[Token(Token = "0x600068F")]
		[Address(RVA = "0x2F97908", Offset = "0x2F93908", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000690")]
		[Address(RVA = "0x2F97910", Offset = "0x2F93910", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000691")]
	[Address(RVA = "0x2F97918", Offset = "0x2F93918", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000692")]
	[Address(RVA = "0x2F97974", Offset = "0x2F93974", Length = "0x8")]
	public UserProof()
	{
	}
}
