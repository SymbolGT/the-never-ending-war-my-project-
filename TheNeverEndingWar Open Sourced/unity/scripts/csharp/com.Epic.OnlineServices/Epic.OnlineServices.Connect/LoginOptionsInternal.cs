using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AC")]
internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
{
	[Token(Token = "0x4001223")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001224")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Credentials;

	[Token(Token = "0x4001225")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UserLoginInfo;

	[Token(Token = "0x6001C06")]
	[Address(RVA = "0x1BB2208", Offset = "0x1BAE208", Length = "0xEC")]
	public void Set(ref LoginOptions other)
	{
	}

	[Token(Token = "0x6001C07")]
	[Address(RVA = "0x1BB22F4", Offset = "0x1BAE2F4", Length = "0x64")]
	public void Dispose()
	{
	}
}
