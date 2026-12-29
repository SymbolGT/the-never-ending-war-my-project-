using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F3")]
internal struct CopyLobbyDetailsHandleByUiEventIdOptionsInternal : ISettable<CopyLobbyDetailsHandleByUiEventIdOptions>, IDisposable
{
	[Token(Token = "0x4000B34")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B35")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x6001189")]
	[Address(RVA = "0x1B84A34", Offset = "0x1B80A34", Length = "0x14")]
	public void Set(ref CopyLobbyDetailsHandleByUiEventIdOptions other)
	{
		m_ApiVersion = 1;
		m_UiEventId = other.UiEventId__BackingField;
	}

	[Token(Token = "0x600118A")]
	[Address(RVA = "0x1B84A48", Offset = "0x1B80A48", Length = "0x4")]
	public void Dispose()
	{
	}
}
