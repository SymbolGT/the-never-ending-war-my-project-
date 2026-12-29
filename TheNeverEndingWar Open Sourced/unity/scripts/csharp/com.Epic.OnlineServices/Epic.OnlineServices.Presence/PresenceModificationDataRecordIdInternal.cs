using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000EEF")]
	[Address(RVA = "0x1B79D8C", Offset = "0x1B75D8C", Length = "0x58")]
	public void Dispose()
	{
	}
}
