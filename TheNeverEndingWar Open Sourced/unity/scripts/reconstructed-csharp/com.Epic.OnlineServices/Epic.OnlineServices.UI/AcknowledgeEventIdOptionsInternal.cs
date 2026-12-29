using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000056")]
internal struct AcknowledgeEventIdOptionsInternal : ISettable<AcknowledgeEventIdOptions>, IDisposable
{
	[Token(Token = "0x40001FA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001FB")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x40001FC")]
	[FieldOffset(Offset = "0x10")]
	private Result m_Result;

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x1B4A7D4", Offset = "0x1B467D4", Length = "0x1C")]
	public void Set(ref AcknowledgeEventIdOptions other)
	{
		m_ApiVersion = 1;
		m_UiEventId = other.UiEventId__BackingField;
		m_Result = other.Result__BackingField;
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x1B4A7F0", Offset = "0x1B467F0", Length = "0x4")]
	public void Dispose()
	{
	}
}
