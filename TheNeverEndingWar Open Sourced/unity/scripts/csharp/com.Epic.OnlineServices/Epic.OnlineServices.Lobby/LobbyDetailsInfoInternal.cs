using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000443")]
internal struct LobbyDetailsInfoInternal : IGettable<LobbyDetailsInfo>
{
	[Token(Token = "0x4000C26")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C27")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000C28")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyOwnerUserId;

	[Token(Token = "0x4000C29")]
	[FieldOffset(Offset = "0x18")]
	private LobbyPermissionLevel m_PermissionLevel;

	[Token(Token = "0x4000C2A")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_AvailableSlots;

	[Token(Token = "0x4000C2B")]
	[FieldOffset(Offset = "0x20")]
	private uint m_MaxMembers;

	[Token(Token = "0x4000C2C")]
	[FieldOffset(Offset = "0x24")]
	private int m_AllowInvites;

	[Token(Token = "0x4000C2D")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_BucketId;

	[Token(Token = "0x4000C2E")]
	[FieldOffset(Offset = "0x30")]
	private int m_AllowHostMigration;

	[Token(Token = "0x4000C2F")]
	[FieldOffset(Offset = "0x34")]
	private int m_RTCRoomEnabled;

	[Token(Token = "0x4000C30")]
	[FieldOffset(Offset = "0x38")]
	private int m_AllowJoinById;

	[Token(Token = "0x4000C31")]
	[FieldOffset(Offset = "0x3C")]
	private int m_RejoinAfterKickRequiresInvite;

	[Token(Token = "0x4000C32")]
	[FieldOffset(Offset = "0x40")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000C33")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x4000C34")]
	[FieldOffset(Offset = "0x50")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x60012D9")]
	[Address(RVA = "0x1B87A2C", Offset = "0x1B83A2C", Length = "0x1F4")]
	public void Get(out LobbyDetailsInfo other)
	{
		other = default;
	}
}
