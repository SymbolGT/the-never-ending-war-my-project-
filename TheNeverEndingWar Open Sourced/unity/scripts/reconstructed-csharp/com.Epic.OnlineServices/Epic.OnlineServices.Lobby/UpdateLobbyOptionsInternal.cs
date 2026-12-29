using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004E4")]
internal struct UpdateLobbyOptionsInternal : ISettable<UpdateLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000D7E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D7F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyModificationHandle;

	[Token(Token = "0x600153C")]
	[Address(RVA = "0x1B8C168", Offset = "0x1B88168", Length = "0x7C")]
	public void Set(ref UpdateLobbyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LobbyModificationHandle__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UpdateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600153D")]
	[Address(RVA = "0x1B95404", Offset = "0x1B91404", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UpdateLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
