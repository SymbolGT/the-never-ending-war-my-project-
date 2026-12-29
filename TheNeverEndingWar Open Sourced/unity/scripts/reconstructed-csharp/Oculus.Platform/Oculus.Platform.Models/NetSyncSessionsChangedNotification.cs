using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000144")]
public class NetSyncSessionsChangedNotification
{
	[JsonProperty("connection_id")]
	[Preserve]
	[Token(Token = "0x17000100")]
	[field: Token(Token = "0x40003CF")]
	[field: FieldOffset(Offset = "0x10")]
	public long ConnectionId
	{
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x2F96BB8", Offset = "0x2F92BB8", Length = "0x8")]
		get;
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x2F96BC0", Offset = "0x2F92BC0", Length = "0x8")]
		set;
	}

	[JsonProperty("sessions")]
	[Preserve]
	[Token(Token = "0x17000101")]
	[field: Token(Token = "0x40003D0")]
	[field: FieldOffset(Offset = "0x18")]
	public NetSyncSessionList Sessions
	{
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x2F96BC8", Offset = "0x2F92BC8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x2F96BD0", Offset = "0x2F92BD0", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005EB")]
	[Address(RVA = "0x2F96BD8", Offset = "0x2F92BD8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005EC")]
	[Address(RVA = "0x2F96C34", Offset = "0x2F92C34", Length = "0x8")]
	public NetSyncSessionsChangedNotification()
	{
	}
}
