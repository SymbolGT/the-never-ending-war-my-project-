using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000885")]
internal struct OnPeerConnectionEstablishedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionEstablishedInfo>
{
	[Token(Token = "0x40017DB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017DC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017DD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017DE")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x40017DF")]
	[FieldOffset(Offset = "0x20")]
	private ConnectionEstablishedType m_ConnectionType;

	[Token(Token = "0x40017E0")]
	[FieldOffset(Offset = "0x24")]
	private NetworkConnectionType m_NetworkType;

	[Token(Token = "0x170008E1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002361")]
		[Address(RVA = "0x1BD0F3C", Offset = "0x1BCCF3C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002362")]
	[Address(RVA = "0x1BD0F44", Offset = "0x1BCCF44", Length = "0x150")]
	public void Get(out OnPeerConnectionEstablishedInfo other)
	{
		other = default;
	}
}
