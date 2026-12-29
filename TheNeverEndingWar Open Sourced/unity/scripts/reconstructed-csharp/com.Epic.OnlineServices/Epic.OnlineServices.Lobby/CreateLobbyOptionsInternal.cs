using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F9")]
internal struct CreateLobbyOptionsInternal : ISettable<CreateLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000B50")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B51")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000B52")]
	[FieldOffset(Offset = "0x10")]
	private uint m_MaxLobbyMembers;

	[Token(Token = "0x4000B53")]
	[FieldOffset(Offset = "0x14")]
	private LobbyPermissionLevel m_PermissionLevel;

	[Token(Token = "0x4000B54")]
	[FieldOffset(Offset = "0x18")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000B55")]
	[FieldOffset(Offset = "0x1C")]
	private int m_AllowInvites;

	[Token(Token = "0x4000B56")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_BucketId;

	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0x28")]
	private int m_DisableHostMigration;

	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0x2C")]
	private int m_EnableRTCRoom;

	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_LocalRTCOptions;

	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0x40")]
	private int m_EnableJoinById;

	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0x44")]
	private int m_RejoinAfterKickRequiresInvite;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0x50")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0x54")]
	private int m_CrossplayOptOut;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0x58")]
	private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

	[Token(Token = "0x60011B9")]
	[Address(RVA = "0x1B84D84", Offset = "0x1B80D84", Length = "0x190")]
	public unsafe void Set(ref CreateLobbyOptions other)
	{
		Dispose();
		m_ApiVersion = 10;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		m_MaxLobbyMembers = other.MaxLobbyMembers__BackingField;
		m_PermissionLevel = other.PermissionLevel__BackingField;
		Helper.Set(other.PresenceEnabled__BackingField, ref to);
		Helper.Set(other.AllowInvites__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 28)));
		Helper.Set(other.BucketId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.DisableHostMigration__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Set(other.EnableRTCRoom__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 44)));
		object obj = default;
		Helper.Set<LocalRTCOptions, LocalRTCOptionsInternal>((LocalRTCOptions?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Set(other.LobbyId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Set(other.EnableJoinById__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
		Helper.Set(other.RejoinAfterKickRequiresInvite__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 68)));
		Helper.Set(other.AllowedPlatformIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72)), out System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80)), false);
		Helper.Set(other.CrossplayOptOut__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 84)));
		m_RTCRoomJoinActionType = other.RTCRoomJoinActionType__BackingField;
	}

	[Token(Token = "0x60011BA")]
	[Address(RVA = "0x1B84F14", Offset = "0x1B80F14", Length = "0x88")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72)));
	}
}
