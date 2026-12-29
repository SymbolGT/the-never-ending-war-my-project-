using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000117")]
internal struct CopySessionHandleByUiEventIdOptionsInternal : ISettable<CopySessionHandleByUiEventIdOptions>, IDisposable
{
	[Token(Token = "0x400042F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000430")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x1B5548C", Offset = "0x1B5148C", Length = "0x14")]
	public void Set(ref CopySessionHandleByUiEventIdOptions other)
	{
		m_ApiVersion = 1;
		m_UiEventId = other.UiEventId__BackingField;
	}

	[Token(Token = "0x60006CA")]
	[Address(RVA = "0x1B554A0", Offset = "0x1B514A0", Length = "0x4")]
	public void Dispose()
	{
	}
}
