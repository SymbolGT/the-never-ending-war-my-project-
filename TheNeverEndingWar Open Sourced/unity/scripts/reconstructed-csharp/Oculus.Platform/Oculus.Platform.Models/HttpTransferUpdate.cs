using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000121")]
public class HttpTransferUpdate
{
	[JsonProperty("bytes")]
	[Preserve]
	[Token(Token = "0x17000097")]
	[field: Token(Token = "0x4000362")]
	[field: FieldOffset(Offset = "0x10")]
	public byte[] Payload
	{
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x2F95680", Offset = "0x2F91680", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x2F95688", Offset = "0x2F91688", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("id")]
	[Preserve]
	[Token(Token = "0x17000098")]
	[field: Token(Token = "0x4000363")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong ID
	{
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x2F95690", Offset = "0x2F91690", Length = "0x8")]
		get;
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x2F95698", Offset = "0x2F91698", Length = "0x8")]
		set;
	}

	[JsonProperty("is_completed")]
	[Preserve]
	[Token(Token = "0x17000099")]
	[field: Token(Token = "0x4000364")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsCompleted
	{
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x2F956A0", Offset = "0x2F916A0", Length = "0x8")]
		get;
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x2F956A8", Offset = "0x2F916A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x2F956B0", Offset = "0x2F916B0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x2F9570C", Offset = "0x2F9170C", Length = "0x8")]
	public HttpTransferUpdate()
	{
	}
}
