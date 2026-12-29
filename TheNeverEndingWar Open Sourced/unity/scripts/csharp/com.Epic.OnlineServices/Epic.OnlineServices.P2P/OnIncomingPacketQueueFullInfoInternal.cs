using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000880")]
internal struct OnIncomingPacketQueueFullInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingPacketQueueFullInfo>
{
	[Token(Token = "0x40017CE")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40017CF")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_PacketQueueMaxSizeBytes;

	[Token(Token = "0x40017D0")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_PacketQueueCurrentSizeBytes;

	[Token(Token = "0x40017D1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_OverflowPacketLocalUserId;

	[Token(Token = "0x40017D2")]
	[FieldOffset(Offset = "0x20")]
	private byte m_OverflowPacketChannel;

	[Token(Token = "0x40017D3")]
	[FieldOffset(Offset = "0x24")]
	private uint m_OverflowPacketSizeBytes;

	[Token(Token = "0x170008D9")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002347")]
		[Address(RVA = "0x1BD09D0", Offset = "0x1BCC9D0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002348")]
	[Address(RVA = "0x1BD09D8", Offset = "0x1BCC9D8", Length = "0xF0")]
	public void Get(out OnIncomingPacketQueueFullInfo other)
	{
		other = default;
	}
}
