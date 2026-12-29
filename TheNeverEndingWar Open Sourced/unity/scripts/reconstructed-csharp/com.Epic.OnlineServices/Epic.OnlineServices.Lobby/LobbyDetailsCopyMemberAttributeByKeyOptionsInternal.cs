using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyMemberAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.AttrKey__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyMemberAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60012AC")]
	[Address(RVA = "0x1B87808", Offset = "0x1B83808", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyMemberAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyMemberAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
