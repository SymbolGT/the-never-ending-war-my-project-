using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000724")]
internal struct LogEventOptionsInternal : ISettable<LogEventOptions>, IDisposable
{
	[Token(Token = "0x4001361")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001362")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x4001363")]
	[FieldOffset(Offset = "0x10")]
	private uint m_EventId;

	[Token(Token = "0x4001364")]
	[FieldOffset(Offset = "0x14")]
	private uint m_ParamsCount;

	[Token(Token = "0x4001365")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Params;

	[Token(Token = "0x6001D99")]
	[Address(RVA = "0x1BB7A38", Offset = "0x1BB3A38", Length = "0xA8")]
	public void Set(ref LogEventOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle__BackingField;
		m_EventId = other.EventId__BackingField;
		Helper.Set<LogEventParamPair, LogEventParamPairInternal>(other.Params__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), out System.Runtime.CompilerServices.Unsafe.As<LogEventOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 20)), false);
	}

	[Token(Token = "0x6001D9A")]
	[Address(RVA = "0x1BBA0C4", Offset = "0x1BB60C4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
