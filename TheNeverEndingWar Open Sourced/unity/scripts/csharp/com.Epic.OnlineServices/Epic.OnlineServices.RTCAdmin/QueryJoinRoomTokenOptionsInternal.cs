using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BA")]
internal struct QueryJoinRoomTokenOptionsInternal : ISettable<QueryJoinRoomTokenOptions>, IDisposable
{
	[Token(Token = "0x400080A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400080B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400080C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RoomName;

	[Token(Token = "0x400080D")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserIds;

	[Token(Token = "0x400080E")]
	[FieldOffset(Offset = "0x20")]
	private uint m_TargetUserIdsCount;

	[Token(Token = "0x400080F")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_TargetUserIpAddresses;

	[Token(Token = "0x4000810")]
	[FieldOffset(Offset = "0x30")]
	private uint m_TargetUserIpAddressesCount;

	[Token(Token = "0x6000CFA")]
	[Address(RVA = "0x1B70998", Offset = "0x1B6C998", Length = "0xD0")]
	public void Set(ref QueryJoinRoomTokenOptions other)
	{
	}

	[Token(Token = "0x6000CFB")]
	[Address(RVA = "0x1B70A68", Offset = "0x1B6CA68", Length = "0x7C")]
	public void Dispose()
	{
	}
}
