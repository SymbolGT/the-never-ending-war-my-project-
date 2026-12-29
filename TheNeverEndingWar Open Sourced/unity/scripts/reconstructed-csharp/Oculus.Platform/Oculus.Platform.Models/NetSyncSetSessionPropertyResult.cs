using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000145")]
public class NetSyncSetSessionPropertyResult
{
	[JsonProperty("session")]
	[Preserve]
	[Token(Token = "0x17000102")]
	[field: Token(Token = "0x40003D1")]
	[field: FieldOffset(Offset = "0x10")]
	public NetSyncSession Session
	{
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x2F96C3C", Offset = "0x2F92C3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x2F96C44", Offset = "0x2F92C44", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x2F96C4C", Offset = "0x2F92C4C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x2F96CA8", Offset = "0x2F92CA8", Length = "0x8")]
	public NetSyncSetSessionPropertyResult()
	{
	}
}
