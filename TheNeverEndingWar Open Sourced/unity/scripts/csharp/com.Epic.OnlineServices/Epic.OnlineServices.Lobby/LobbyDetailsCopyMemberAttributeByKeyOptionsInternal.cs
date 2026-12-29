using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000435")]
internal struct LobbyDetailsCopyMemberAttributeByKeyOptionsInternal : ISettable<LobbyDetailsCopyMemberAttributeByKeyOptions>, IDisposable
{
	[Token(Token = "0x4000C0A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C0B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000C0C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AttrKey;

	[Token(Token = "0x60012AB")]
	[Address(RVA = "0x1B87114", Offset = "0x1B83114", Length = "0x8C")]
	public void Set(ref LobbyDetailsCopyMemberAttributeByKeyOptions other)
	{
	}

	[Token(Token = "0x60012AC")]
	[Address(RVA = "0x1B87808", Offset = "0x1B83808", Length = "0x64")]
	public void Dispose()
	{
	}
}
