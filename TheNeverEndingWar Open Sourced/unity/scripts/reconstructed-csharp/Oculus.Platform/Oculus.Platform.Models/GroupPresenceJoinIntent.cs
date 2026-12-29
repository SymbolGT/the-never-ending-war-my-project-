using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011B")]
public class GroupPresenceJoinIntent
{
	[JsonProperty("deeplink_message")]
	[Preserve]
	[Token(Token = "0x1700008C")]
	[field: Token(Token = "0x4000357")]
	[field: FieldOffset(Offset = "0x10")]
	public string DeeplinkMessage
	{
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0x2F95378", Offset = "0x2F91378", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0x2F95380", Offset = "0x2F91380", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("destination_api_name")]
	[Preserve]
	[Token(Token = "0x1700008D")]
	[field: Token(Token = "0x4000358")]
	[field: FieldOffset(Offset = "0x18")]
	public string DestinationApiName
	{
		[Token(Token = "0x60004B4")]
		[Address(RVA = "0x2F95388", Offset = "0x2F91388", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0x2F95390", Offset = "0x2F91390", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x1700008E")]
	[field: Token(Token = "0x4000359")]
	[field: FieldOffset(Offset = "0x20")]
	public string LobbySessionId
	{
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0x2F95398", Offset = "0x2F91398", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004B7")]
		[Address(RVA = "0x2F953A0", Offset = "0x2F913A0", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x1700008F")]
	[field: Token(Token = "0x400035A")]
	[field: FieldOffset(Offset = "0x28")]
	public string MatchSessionId
	{
		[Token(Token = "0x60004B8")]
		[Address(RVA = "0x2F953A8", Offset = "0x2F913A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004B9")]
		[Address(RVA = "0x2F953B0", Offset = "0x2F913B0", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x2F953B8", Offset = "0x2F913B8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x2F95414", Offset = "0x2F91414", Length = "0x8")]
	public GroupPresenceJoinIntent()
	{
	}
}
