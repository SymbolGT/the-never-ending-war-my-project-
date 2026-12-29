using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051D")]
internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
{
	[Token(Token = "0x4000E0C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E0D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E0E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DateOfBirth;

	[Token(Token = "0x4000E0F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x60015FD")]
	[Address(RVA = "0x1B98180", Offset = "0x1B94180", Length = "0x9C")]
	public void Set(ref CreateUserOptions other)
	{
	}

	[Token(Token = "0x60015FE")]
	[Address(RVA = "0x1B9821C", Offset = "0x1B9421C", Length = "0x70")]
	public void Dispose()
	{
	}
}
