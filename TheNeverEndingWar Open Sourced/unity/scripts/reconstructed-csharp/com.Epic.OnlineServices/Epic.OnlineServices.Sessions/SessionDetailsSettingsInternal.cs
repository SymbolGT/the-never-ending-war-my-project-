using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000189")]
internal struct SessionDetailsSettingsInternal : IGettable<SessionDetailsSettings>
{
	[Token(Token = "0x40004FA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004FB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_BucketId;

	[Token(Token = "0x40004FC")]
	[FieldOffset(Offset = "0x10")]
	private uint m_NumPublicConnections;

	[Token(Token = "0x40004FD")]
	[FieldOffset(Offset = "0x14")]
	private int m_AllowJoinInProgress;

	[Token(Token = "0x40004FE")]
	[FieldOffset(Offset = "0x18")]
	private OnlineSessionPermissionLevel m_PermissionLevel;

	[Token(Token = "0x40004FF")]
	[FieldOffset(Offset = "0x1C")]
	private int m_InvitesAllowed;

	[Token(Token = "0x4000500")]
	[FieldOffset(Offset = "0x20")]
	private int m_SanctionsEnabled;

	[Token(Token = "0x4000501")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x4000502")]
	[FieldOffset(Offset = "0x30")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x6000858")]
	[Address(RVA = "0x1B5BDA8", Offset = "0x1B57DA8", Length = "0x138")]
	public unsafe void Get(out SessionDetailsSettings other)
	{
		other.BucketId__BackingField = null;
		other.PermissionLevel__BackingField = OnlineSessionPermissionLevel.PublicAdvertised;
		// not recovered: Unmanaged memory load: [3CDC908]
		object obj = 0;
		Helper.Get(m_BucketId, out Utf8String to);
		other.BucketId__BackingField = to;
		// not recovered: Method not found @1833880
		other.NumPublicConnections__BackingField = m_NumPublicConnections;
		Helper.Get(m_AllowJoinInProgress, out bool to2);
		other.AllowJoinInProgress__BackingField = to2;
		other.PermissionLevel__BackingField = m_PermissionLevel;
		Helper.Get(m_InvitesAllowed, out bool to3);
		other.InvitesAllowed__BackingField = to3;
		Helper.Get(m_SanctionsEnabled, out bool to4);
		other.SanctionsEnabled__BackingField = to4;
		Helper.Get(m_AllowedPlatformIds, out uint[] to5, m_AllowedPlatformIdsCount, false);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj2 = to5;
		// not recovered: Method not found @1833880
	}
}
