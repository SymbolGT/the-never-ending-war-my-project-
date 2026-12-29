using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000120")]
public class SendInvitesResult
{
	[JsonProperty("invites")]
	[Preserve]
	[Token(Token = "0x17000096")]
	[field: Token(Token = "0x4000361")]
	[field: FieldOffset(Offset = "0x10")]
	public ApplicationInviteList Invites
	{
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x2F9560C", Offset = "0x2F9160C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x2F95614", Offset = "0x2F91614", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x2F9561C", Offset = "0x2F9161C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x2F95678", Offset = "0x2F91678", Length = "0x8")]
	public SendInvitesResult()
	{
	}
}
