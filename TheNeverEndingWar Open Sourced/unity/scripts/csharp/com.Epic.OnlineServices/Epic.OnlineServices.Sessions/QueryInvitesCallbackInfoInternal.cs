using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000169")]
internal struct QueryInvitesCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryInvitesCallbackInfo>
{
	[Token(Token = "0x40004A0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40004A1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40004A2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000137")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x1B5ABA0", Offset = "0x1B56BA0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x1B5ABA8", Offset = "0x1B56BA8", Length = "0xD4")]
	public void Get(out QueryInvitesCallbackInfo other)
	{
		other = default;
	}
}
