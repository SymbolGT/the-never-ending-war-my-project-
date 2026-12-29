using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000339")]
internal struct PresenceModificationSetDataOptionsInternal : ISettable<PresenceModificationSetDataOptions>, IDisposable
{
	[Token(Token = "0x4000962")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000963")]
	[FieldOffset(Offset = "0x4")]
	private int m_RecordsCount;

	[Token(Token = "0x4000964")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Records;

	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0x1B79700", Offset = "0x1B75700", Length = "0x98")]
	public void Set(ref PresenceModificationSetDataOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set<DataRecord, DataRecordInternal>(other.Records__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), out System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetDataOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4)), false);
	}

	[Token(Token = "0x6000EF7")]
	[Address(RVA = "0x1B79E5C", Offset = "0x1B75E5C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
