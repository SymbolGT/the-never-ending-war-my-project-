using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000423")]
internal struct LeaveLobbyOptionsInternal : ISettable<LeaveLobbyOptions>, IDisposable
{
	[Token(Token = "0x4000BE5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000BE6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BE7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x600126D")]
	[Address(RVA = "0x1B8671C", Offset = "0x1B8271C", Length = "0x8C")]
	public void Set(ref LeaveLobbyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LeaveLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.LobbyId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LeaveLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x600126E")]
	[Address(RVA = "0x1B867A8", Offset = "0x1B827A8", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LeaveLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LeaveLobbyOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
