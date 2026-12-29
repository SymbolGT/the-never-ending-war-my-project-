using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000343")]
internal struct PresenceModificationSetTemplateDataOptionsValueInternal : ISettable<PresenceModificationSetTemplateDataOptionsValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000977")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsInt32;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000978")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsStringId;

	[Token(Token = "0x6000F12")]
	[Address(RVA = "0x1B7A1B4", Offset = "0x1B761B4", Length = "0xCC")]
	public void Set(ref PresenceModificationSetTemplateDataOptionsValue other)
	{
		Dispose();
		Utf8String asStringId;
		if (other.m_ValueType != PresenceModificationTemplateType.String)
		{
			if (other.m_ValueType != PresenceModificationTemplateType.Int)
			{
				return;
			}
			Helper.Set<int>(other.m_AsInt32, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsValueInternal, int>(ref this));
			if (other.m_ValueType != PresenceModificationTemplateType.String)
			{
				return;
			}
			asStringId = other.m_AsStringId;
		}
		else
		{
			asStringId = other.m_AsStringId;
		}
		Helper.Set(asStringId, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsValueInternal, IntPtr>(ref this));
	}

	[Token(Token = "0x6000F13")]
	[Address(RVA = "0x1B7A280", Offset = "0x1B76280", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsValueInternal, IntPtr>(ref this));
	}
}
