using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003CA")]
internal struct EndPlayerSessionOptionsAccountIdInternal : ISettable<EndPlayerSessionOptionsAccountId>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AD0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_Epic;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AD1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_External;

	[Token(Token = "0x6001134")]
	[Address(RVA = "0x1B83568", Offset = "0x1B7F568", Length = "0xC8")]
	public void Set(ref EndPlayerSessionOptionsAccountId other)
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
			Helper.Set((Handle)other.m_Epic, ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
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
		Helper.Set(external, ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
	}

	[Token(Token = "0x6001135")]
	[Address(RVA = "0x1B83630", Offset = "0x1B7F630", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsAccountIdInternal, IntPtr>(ref this));
	}
}
