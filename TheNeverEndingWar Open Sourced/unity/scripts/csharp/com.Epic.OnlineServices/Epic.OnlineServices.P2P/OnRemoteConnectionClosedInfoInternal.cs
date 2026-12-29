using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000894")]
internal struct OnRemoteConnectionClosedInfoInternal : ICallbackInfoInternal, IGettable<OnRemoteConnectionClosedInfo>
{
	[Token(Token = "0x40017F7")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017F8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017F9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017FA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x40017FB")]
	[FieldOffset(Offset = "0x20")]
	private ConnectionClosedReason m_Reason;

	[Token(Token = "0x170008F3")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60023A3")]
		[Address(RVA = "0x1BD1F64", Offset = "0x1BCDF64", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60023A4")]
	[Address(RVA = "0x1BD1F6C", Offset = "0x1BCDF6C", Length = "0x148")]
	public void Get(out OnRemoteConnectionClosedInfo other)
	{
		other = default;
	}
}
