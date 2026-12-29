using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087B")]
internal struct OnIncomingConnectionRequestInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingConnectionRequestInfo>
{
	[Token(Token = "0x40017C3")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017C4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40017C5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RemoteUserId;

	[Token(Token = "0x40017C6")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SocketId;

	[Token(Token = "0x170008D1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600232D")]
		[Address(RVA = "0x1BD0448", Offset = "0x1BCC448", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600232E")]
	[Address(RVA = "0x1BD0450", Offset = "0x1BCC450", Length = "0x140")]
	public void Get(out OnIncomingConnectionRequestInfo other)
	{
		other = default;
	}
}
