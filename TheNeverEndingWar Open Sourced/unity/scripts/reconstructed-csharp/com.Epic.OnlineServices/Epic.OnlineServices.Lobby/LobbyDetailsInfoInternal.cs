using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out LobbyDetailsInfo other)
	{
		other.LobbyId__BackingField = null;
		other.PermissionLevel__BackingField = LobbyPermissionLevel.Publicadvertised;
		other.BucketId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		other.AllowedPlatformIds__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDC908]
		object obj2 = 0;
		Helper.Get(m_LobbyId, out Utf8String to);
		other.LobbyId__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		other.PermissionLevel__BackingField = m_PermissionLevel;
		other.AvailableSlots__BackingField = m_AvailableSlots;
		other.MaxMembers__BackingField = m_MaxMembers;
		Helper.Get(m_AllowInvites, out bool to2);
		other.AllowInvites__BackingField = to2;
		Helper.Get(m_BucketId, out Utf8String to3);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj5 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_AllowHostMigration, out bool to4);
		other.AllowHostMigration__BackingField = to4;
		Helper.Get(m_RTCRoomEnabled, out bool to5);
		other.RTCRoomEnabled__BackingField = to5;
		Helper.Get(m_AllowJoinById, out bool to6);
		other.AllowJoinById__BackingField = to6;
		Helper.Get(m_RejoinAfterKickRequiresInvite, out bool to7);
		other.RejoinAfterKickRequiresInvite__BackingField = to7;
		Helper.Get(m_PresenceEnabled, out bool to8);
		other.PresenceEnabled__BackingField = to8;
		Helper.Get(m_AllowedPlatformIds, out uint[] to9, m_AllowedPlatformIdsCount, false);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj6 = to9;
		// not recovered: Method not found @1833880
	}
}
