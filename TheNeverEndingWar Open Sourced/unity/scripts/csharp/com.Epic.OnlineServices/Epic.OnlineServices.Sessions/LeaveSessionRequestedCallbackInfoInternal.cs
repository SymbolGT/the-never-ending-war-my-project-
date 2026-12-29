using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000135")]
internal struct LeaveSessionRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveSessionRequestedCallbackInfo>
{
	[Token(Token = "0x400047D")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400047E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400047F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SessionName;

	[Token(Token = "0x17000123")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000735")]
		[Address(RVA = "0x1B56218", Offset = "0x1B52218", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000736")]
	[Address(RVA = "0x1B56220", Offset = "0x1B52220", Length = "0xEC")]
	public void Get(out LeaveSessionRequestedCallbackInfo other)
	{
		other = default;
	}
}
