using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011C")]
public class GroupPresenceLeaveIntent
{
	[JsonProperty("destination_api_name")]
	[Preserve]
	[Token(Token = "0x17000090")]
	[field: Token(Token = "0x400035B")]
	[field: FieldOffset(Offset = "0x10")]
	public string DestinationApiName
	{
		[Token(Token = "0x60004BC")]
		[Address(RVA = "0x2F9541C", Offset = "0x2F9141C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0x2F95424", Offset = "0x2F91424", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x17000091")]
	[field: Token(Token = "0x400035C")]
	[field: FieldOffset(Offset = "0x18")]
	public string LobbySessionId
	{
		[Token(Token = "0x60004BE")]
		[Address(RVA = "0x2F9542C", Offset = "0x2F9142C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0x2F95434", Offset = "0x2F91434", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x17000092")]
	[field: Token(Token = "0x400035D")]
	[field: FieldOffset(Offset = "0x20")]
	public string MatchSessionId
	{
		[Token(Token = "0x60004C0")]
		[Address(RVA = "0x2F9543C", Offset = "0x2F9143C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004C1")]
		[Address(RVA = "0x2F95444", Offset = "0x2F91444", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x2F9544C", Offset = "0x2F9144C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x2F954A8", Offset = "0x2F914A8", Length = "0x8")]
	public GroupPresenceLeaveIntent()
	{
	}
}
