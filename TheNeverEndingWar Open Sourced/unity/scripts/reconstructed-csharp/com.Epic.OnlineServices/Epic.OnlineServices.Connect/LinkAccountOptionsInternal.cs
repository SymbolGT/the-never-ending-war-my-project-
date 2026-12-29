using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A8")]
internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
{
	[Token(Token = "0x4001216")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001217")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001218")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x6001BF4")]
	[Address(RVA = "0x1BB1F30", Offset = "0x1BADF30", Length = "0x8C")]
	public void Set(ref LinkAccountOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.ContinuanceToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001BF5")]
	[Address(RVA = "0x1BB1FBC", Offset = "0x1BADFBC", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LinkAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
