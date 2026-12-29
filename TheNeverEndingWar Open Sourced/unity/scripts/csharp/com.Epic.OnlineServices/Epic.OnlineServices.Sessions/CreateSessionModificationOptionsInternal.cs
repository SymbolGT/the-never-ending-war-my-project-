using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200011B")]
internal struct CreateSessionModificationOptionsInternal : ISettable<CreateSessionModificationOptions>, IDisposable
{
	[Token(Token = "0x400043C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400043D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x400043E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_BucketId;

	[Token(Token = "0x400043F")]
	[FieldOffset(Offset = "0x18")]
	private uint m_MaxPlayers;

	[Token(Token = "0x4000440")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000441")]
	[FieldOffset(Offset = "0x28")]
	private int m_PresenceEnabled;

	[Token(Token = "0x4000442")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_SessionId;

	[Token(Token = "0x4000443")]
	[FieldOffset(Offset = "0x38")]
	private int m_SanctionsEnabled;

	[Token(Token = "0x4000444")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_AllowedPlatformIds;

	[Token(Token = "0x4000445")]
	[FieldOffset(Offset = "0x48")]
	private uint m_AllowedPlatformIdsCount;

	[Token(Token = "0x60006DF")]
	[Address(RVA = "0x1B55600", Offset = "0x1B51600", Length = "0xE8")]
	public void Set(ref CreateSessionModificationOptions other)
	{
	}

	[Token(Token = "0x60006E0")]
	[Address(RVA = "0x1B556E8", Offset = "0x1B516E8", Length = "0x74")]
	public void Dispose()
	{
	}
}
