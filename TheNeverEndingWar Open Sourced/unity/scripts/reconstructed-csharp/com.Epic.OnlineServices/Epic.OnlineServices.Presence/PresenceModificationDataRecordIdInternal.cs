using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000335")]
internal struct PresenceModificationDataRecordIdInternal : ISettable<PresenceModificationDataRecordId>, IDisposable
{
	[Token(Token = "0x400095B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400095C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x6000EEE")]
	[Address(RVA = "0x1B79D10", Offset = "0x1B75D10", Length = "0x7C")]
	public void Set(ref PresenceModificationDataRecordId other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationDataRecordIdInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000EEF")]
	[Address(RVA = "0x1B79D8C", Offset = "0x1B75D8C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationDataRecordIdInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
