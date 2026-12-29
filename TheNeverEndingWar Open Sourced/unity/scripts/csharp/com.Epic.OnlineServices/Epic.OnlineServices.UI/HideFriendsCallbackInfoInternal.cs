using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000068")]
internal struct HideFriendsCallbackInfoInternal : ICallbackInfoInternal, IGettable<HideFriendsCallbackInfo>
{
	[Token(Token = "0x4000210")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000211")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000212")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000054")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000449")]
		[Address(RVA = "0x1B4AAF4", Offset = "0x1B46AF4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600044A")]
	[Address(RVA = "0x1B4AAFC", Offset = "0x1B46AFC", Length = "0xD0")]
	public void Get(out HideFriendsCallbackInfo other)
	{
		other = default;
	}
}
