using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000152")]
public class LaunchFriendRequestFlowResult
{
	[JsonProperty("did_cancel")]
	[Preserve]
	[Token(Token = "0x17000119")]
	[field: Token(Token = "0x40003E8")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidCancel
	{
		[Token(Token = "0x6000633")]
		[Address(RVA = "0x2F97288", Offset = "0x2F93288", Length = "0x8")]
		get;
		[Token(Token = "0x6000634")]
		[Address(RVA = "0x2F97290", Offset = "0x2F93290", Length = "0x8")]
		set;
	}

	[JsonProperty("did_send_request")]
	[Preserve]
	[Token(Token = "0x1700011A")]
	[field: Token(Token = "0x40003E9")]
	[field: FieldOffset(Offset = "0x11")]
	public bool DidSendRequest
	{
		[Token(Token = "0x6000635")]
		[Address(RVA = "0x2F97298", Offset = "0x2F93298", Length = "0x8")]
		get;
		[Token(Token = "0x6000636")]
		[Address(RVA = "0x2F972A0", Offset = "0x2F932A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000637")]
	[Address(RVA = "0x2F972A8", Offset = "0x2F932A8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000638")]
	[Address(RVA = "0x2F97304", Offset = "0x2F93304", Length = "0x8")]
	public LaunchFriendRequestFlowResult()
	{
	}
}
