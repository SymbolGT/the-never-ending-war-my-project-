using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011D")]
public class InvitePanelResultInfo
{
	[JsonProperty("invites_sent")]
	[Preserve]
	[Token(Token = "0x17000093")]
	[field: Token(Token = "0x400035E")]
	[field: FieldOffset(Offset = "0x10")]
	public bool InvitesSent
	{
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x2F954B0", Offset = "0x2F914B0", Length = "0x8")]
		get;
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x2F954B8", Offset = "0x2F914B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x2F954C0", Offset = "0x2F914C0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x2F9551C", Offset = "0x2F9151C", Length = "0x8")]
	public InvitePanelResultInfo()
	{
	}
}
