using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000337")]
internal struct PresenceModificationDeleteDataOptionsInternal : ISettable<PresenceModificationDeleteDataOptions>, IDisposable
{
	[Token(Token = "0x400095E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400095F")]
	[FieldOffset(Offset = "0x4")]
	private int m_RecordsCount;

	[Token(Token = "0x4000960")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Records;

	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0x1B795B4", Offset = "0x1B755B4", Length = "0x98")]
	public void Set(ref PresenceModificationDeleteDataOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set<PresenceModificationDataRecordId, PresenceModificationDataRecordIdInternal>(other.Records__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationDeleteDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), out System.Runtime.CompilerServices.Unsafe.As<PresenceModificationDeleteDataOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4)), false);
	}

	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0x1B79DF4", Offset = "0x1B75DF4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationDeleteDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
