using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000194")]
internal struct SessionModificationRemoveAttributeOptionsInternal : ISettable<SessionModificationRemoveAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000525")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000526")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x6000895")]
	[Address(RVA = "0x1B5C5A4", Offset = "0x1B585A4", Length = "0x7C")]
	public void Set(ref SessionModificationRemoveAttributeOptions other)
	{
	}

	[Token(Token = "0x6000896")]
	[Address(RVA = "0x1B5CDB8", Offset = "0x1B58DB8", Length = "0x58")]
	public void Dispose()
	{
	}
}
