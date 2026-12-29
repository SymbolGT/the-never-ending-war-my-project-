using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011E")]
public class LaunchInvitePanelFlowResult
{
	[JsonProperty("invited_users")]
	[Preserve]
	[Token(Token = "0x17000094")]
	[field: Token(Token = "0x400035F")]
	[field: FieldOffset(Offset = "0x10")]
	public UserList InvitedUsers
	{
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x2F95524", Offset = "0x2F91524", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x2F9552C", Offset = "0x2F9152C", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x2F95534", Offset = "0x2F91534", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x2F95590", Offset = "0x2F91590", Length = "0x8")]
	public LaunchInvitePanelFlowResult()
	{
	}
}
