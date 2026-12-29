using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000AA")]
public class RosterOptions
{
	[JsonProperty("suggested_users")]
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[Preserve]
	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x10")]
	public ulong[] SuggestedUsers;

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x2F77BCC", Offset = "0x2F73BCC", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x600024F")]
	[Address(RVA = "0x2F77C28", Offset = "0x2F73C28", Length = "0x8")]
	public RosterOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000250")]
	[Address(RVA = "0x2F77C30", Offset = "0x2F73C30", Length = "0x8")]
	public void SetSuggestedUsers(ulong[] value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000251")]
	[Address(RVA = "0x2F77C38", Offset = "0x2F73C38", Length = "0x154")]
	public void AddSuggestedUser(ulong userID)
	{
	}

	[Preserve]
	[Token(Token = "0x6000252")]
	[Address(RVA = "0x2F77D8C", Offset = "0x2F73D8C", Length = "0xC")]
	public void ClearSuggestedUsers()
	{
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x2F77D98", Offset = "0x2F73D98", Length = "0x14")]
	~RosterOptions()
	{
	}
}
