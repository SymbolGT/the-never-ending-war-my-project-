using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C1")]
internal struct UnregisterPlayersOptionsInternal : ISettable<UnregisterPlayersOptions>, IDisposable
{
	[Token(Token = "0x40005B1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005B2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionName;

	[Token(Token = "0x40005B3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayersToUnregister;

	[Token(Token = "0x40005B4")]
	[FieldOffset(Offset = "0x18")]
	private uint m_PlayersToUnregisterCount;

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x1B602B4", Offset = "0x1B5C2B4", Length = "0xA8")]
	public void Set(ref UnregisterPlayersOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.SessionName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlayersOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((System.__Canon[])(object)other.PlayersToUnregister__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlayersOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), out System.Runtime.CompilerServices.Unsafe.As<UnregisterPlayersOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), false);
	}

	[Token(Token = "0x6000931")]
	[Address(RVA = "0x1B60A98", Offset = "0x1B5CA98", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlayersOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UnregisterPlayersOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
