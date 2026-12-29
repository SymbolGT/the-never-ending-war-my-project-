using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A5")]
internal struct ShowFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowFriendsCallbackInfo>
{
	[Token(Token = "0x400030C")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400030D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700008C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x1B4DB14", Offset = "0x1B49B14", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600051A")]
	[Address(RVA = "0x1B4DB1C", Offset = "0x1B49B1C", Length = "0xD0")]
	public void Get(out ShowFriendsCallbackInfo other)
	{
		other = default;
	}
}
