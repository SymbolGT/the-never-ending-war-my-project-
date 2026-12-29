using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003C6")]
internal struct BeginPlayerSessionOptionsAccountIdInternal : ISettable<BeginPlayerSessionOptionsAccountId>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AC7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_Epic;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AC8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_External;

	[Token(Token = "0x6001126")]
	[Address(RVA = "0x1B83154", Offset = "0x1B7F154", Length = "0xC8")]
	public void Set(ref BeginPlayerSessionOptionsAccountId other)
	{
		Dispose();
		Utf8String external;
		if (other.m_AccountIdType != MetricsAccountIdType.External)
		{
			bool flag = other.m_AccountIdType == MetricsAccountIdType.Epic;
			object obj = !flag;
			if (obj != null)
			{
				return;
			}
			Helper.Set((Handle)other.m_Epic, ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
			if (other.m_AccountIdType != MetricsAccountIdType.External)
			{
				return;
			}
			external = other.m_External;
		}
		else
		{
			external = other.m_External;
		}
		Helper.Set(external, ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
	}

	[Token(Token = "0x6001127")]
	[Address(RVA = "0x1B8321C", Offset = "0x1B7F21C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
	}
}
