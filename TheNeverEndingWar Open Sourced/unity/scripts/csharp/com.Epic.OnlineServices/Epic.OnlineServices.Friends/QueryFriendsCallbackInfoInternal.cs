using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000593")]
internal struct QueryFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFriendsCallbackInfo>
{
	[Token(Token = "0x4000F09")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000F0A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000F0B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000584")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60017AC")]
		[Address(RVA = "0x1BA03B8", Offset = "0x1B9C3B8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60017AD")]
	[Address(RVA = "0x1BA03C0", Offset = "0x1B9C3C0", Length = "0xD4")]
	public void Get(out QueryFriendsCallbackInfo other)
	{
		other = default;
	}
}
