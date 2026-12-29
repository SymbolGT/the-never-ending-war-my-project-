using System;
using Cpp2ILInjected;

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
	public void Get(out SessionDetailsSettings other)
	{
		other = default;
	}
}
