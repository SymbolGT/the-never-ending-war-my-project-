using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EB")]
internal struct UserLoginInfoInternal : ISettable<UserLoginInfo>, IDisposable
{
	[Token(Token = "0x4001278")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001279")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x400127A")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_NsaIdToken;

	[Token(Token = "0x6001CEC")]
	[Address(RVA = "0x1BB6AF8", Offset = "0x1BB2AF8", Length = "0x8C")]
	public void Set(ref UserLoginInfo other)
	{
	}

	[Token(Token = "0x6001CED")]
	[Address(RVA = "0x1BB6B84", Offset = "0x1BB2B84", Length = "0x64")]
	public void Dispose()
	{
	}
}
