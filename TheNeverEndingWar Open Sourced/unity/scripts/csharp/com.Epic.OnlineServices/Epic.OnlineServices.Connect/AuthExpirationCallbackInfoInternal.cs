using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000681")]
internal struct AuthExpirationCallbackInfoInternal : ICallbackInfoInternal, IGettable<AuthExpirationCallbackInfo>
{
	[Token(Token = "0x400119D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400119E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700069B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B5E")]
		[Address(RVA = "0x1BAEF20", Offset = "0x1BAAF20", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001B5F")]
	[Address(RVA = "0x1BAEF28", Offset = "0x1BAAF28", Length = "0xC8")]
	public void Get(out AuthExpirationCallbackInfo other)
	{
		other = default;
	}
}
