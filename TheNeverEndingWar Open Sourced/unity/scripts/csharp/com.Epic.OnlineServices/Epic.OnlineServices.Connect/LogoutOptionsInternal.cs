using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B2")]
internal struct LogoutOptionsInternal : ISettable<LogoutOptions>, IDisposable
{
	[Token(Token = "0x4001235")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001236")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001C20")]
	[Address(RVA = "0x1BB25D0", Offset = "0x1BAE5D0", Length = "0x7C")]
	public void Set(ref LogoutOptions other)
	{
	}

	[Token(Token = "0x6001C21")]
	[Address(RVA = "0x1BB264C", Offset = "0x1BAE64C", Length = "0x58")]
	public void Dispose()
	{
	}
}
