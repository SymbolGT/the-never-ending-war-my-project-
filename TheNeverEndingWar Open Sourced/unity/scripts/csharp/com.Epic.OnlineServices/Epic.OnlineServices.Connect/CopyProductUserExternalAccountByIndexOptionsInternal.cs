using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200068A")]
internal struct CopyProductUserExternalAccountByIndexOptionsInternal : ISettable<CopyProductUserExternalAccountByIndexOptions>, IDisposable
{
	[Token(Token = "0x40011CD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011CE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40011CF")]
	[FieldOffset(Offset = "0x10")]
	private uint m_ExternalAccountInfoIndex;

	[Token(Token = "0x6001B90")]
	[Address(RVA = "0x1BB0FB4", Offset = "0x1BACFB4", Length = "0x88")]
	public void Set(ref CopyProductUserExternalAccountByIndexOptions other)
	{
	}

	[Token(Token = "0x6001B91")]
	[Address(RVA = "0x1BB103C", Offset = "0x1BAD03C", Length = "0x58")]
	public void Dispose()
	{
	}
}
