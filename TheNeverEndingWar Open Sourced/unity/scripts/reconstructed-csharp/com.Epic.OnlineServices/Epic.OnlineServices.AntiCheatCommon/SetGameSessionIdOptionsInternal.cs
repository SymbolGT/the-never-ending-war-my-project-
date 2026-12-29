using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200074C")]
internal struct SetGameSessionIdOptionsInternal : ISettable<SetGameSessionIdOptions>, IDisposable
{
	[Token(Token = "0x400141C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400141D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_GameSessionId;

	[Token(Token = "0x6001E7A")]
	[Address(RVA = "0x1BB8EEC", Offset = "0x1BB4EEC", Length = "0x7C")]
	public void Set(ref SetGameSessionIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.GameSessionId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<SetGameSessionIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001E7B")]
	[Address(RVA = "0x1BBB728", Offset = "0x1BB7728", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetGameSessionIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
