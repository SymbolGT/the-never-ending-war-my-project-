using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088A")]
internal struct OnPeerConnectionInterruptedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionInterruptedInfo>
{
	[Token(Token = "0x40017E6")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017E7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017E8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017E9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x170008E7")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002377")]
		[Address(RVA = "0x1BD14E8", Offset = "0x1BCD4E8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002378")]
	[Address(RVA = "0x1BD14F0", Offset = "0x1BCD4F0", Length = "0x140")]
	public void Get(out OnPeerConnectionInterruptedInfo other)
	{
		other = default;
	}
}
