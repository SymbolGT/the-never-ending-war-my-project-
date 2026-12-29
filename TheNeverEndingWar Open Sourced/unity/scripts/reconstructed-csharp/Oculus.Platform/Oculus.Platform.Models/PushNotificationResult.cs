using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014B")]
public class PushNotificationResult
{
	[JsonProperty("id")]
	[Preserve]
	[Token(Token = "0x17000111")]
	[field: Token(Token = "0x40003E0")]
	[field: FieldOffset(Offset = "0x10")]
	public string Id
	{
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x2F96F68", Offset = "0x2F92F68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x2F96F70", Offset = "0x2F92F70", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x2F96F78", Offset = "0x2F92F78", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x2F96FD4", Offset = "0x2F92FD4", Length = "0x8")]
	public PushNotificationResult()
	{
	}
}
