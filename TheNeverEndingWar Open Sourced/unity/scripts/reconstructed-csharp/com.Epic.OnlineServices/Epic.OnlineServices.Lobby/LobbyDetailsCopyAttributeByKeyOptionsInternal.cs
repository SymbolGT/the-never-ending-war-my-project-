using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200042F")]
internal struct LobbyDetailsCopyAttributeByKeyOptionsInternal : ISettable<LobbyDetailsCopyAttributeByKeyOptions>, IDisposable
{
	[Token(Token = "0x4000C00")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C01")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AttrKey;

	[Token(Token = "0x600129D")]
	[Address(RVA = "0x1B86D5C", Offset = "0x1B82D5C", Length = "0x7C")]
	public void Set(ref LobbyDetailsCopyAttributeByKeyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AttrKey__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600129E")]
	[Address(RVA = "0x1B87714", Offset = "0x1B83714", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LobbyDetailsCopyAttributeByKeyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
