using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000638")]
internal struct DisableRequestToJoinOptionsInternal : ISettable<DisableRequestToJoinOptions>, IDisposable
{
	[Token(Token = "0x4001118")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A3E")]
	[Address(RVA = "0x1BAA19C", Offset = "0x1BA619C", Length = "0xC")]
	public void Set(ref DisableRequestToJoinOptions other)
	{
	}

	[Token(Token = "0x6001A3F")]
	[Address(RVA = "0x1BAB024", Offset = "0x1BA7024", Length = "0x4")]
	public void Dispose()
	{
	}
}
