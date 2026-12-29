using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000A8")]
public class InviteOptions
{
	[JsonProperty("suggested_users")]
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[Preserve]
	[Token(Token = "0x4000196")]
	[FieldOffset(Offset = "0x10")]
	public ulong[] SuggestedUsers;

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x2F7796C", Offset = "0x2F7396C", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x6000245")]
	[Address(RVA = "0x2F779C8", Offset = "0x2F739C8", Length = "0x8")]
	public InviteOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000246")]
	[Address(RVA = "0x2F779D0", Offset = "0x2F739D0", Length = "0x8")]
	public void SetSuggestedUsers(ulong[] value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000247")]
	[Address(RVA = "0x2F779D8", Offset = "0x2F739D8", Length = "0x154")]
	public void AddSuggestedUser(ulong userID)
	{
	}

	[Preserve]
	[Token(Token = "0x6000248")]
	[Address(RVA = "0x2F77B2C", Offset = "0x2F73B2C", Length = "0xC")]
	public void ClearSuggestedUsers()
	{
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x2F77B38", Offset = "0x2F73B38", Length = "0x14")]
	~InviteOptions()
	{
	}
}
