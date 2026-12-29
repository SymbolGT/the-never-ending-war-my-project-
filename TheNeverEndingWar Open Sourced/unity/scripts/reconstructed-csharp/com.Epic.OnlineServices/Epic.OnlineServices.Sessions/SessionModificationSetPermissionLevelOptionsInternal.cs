using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A2")]
internal struct SessionModificationSetPermissionLevelOptionsInternal : ISettable<SessionModificationSetPermissionLevelOptions>, IDisposable
{
	[Token(Token = "0x400053B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400053C")]
	[FieldOffset(Offset = "0x4")]
	private OnlineSessionPermissionLevel m_PermissionLevel;

	[Token(Token = "0x60008B1")]
	[Address(RVA = "0x1B5CCFC", Offset = "0x1B58CFC", Length = "0x14")]
	public void Set(ref SessionModificationSetPermissionLevelOptions other)
	{
		m_ApiVersion = 1;
		m_PermissionLevel = other.PermissionLevel__BackingField;
	}

	[Token(Token = "0x60008B2")]
	[Address(RVA = "0x1B5CF94", Offset = "0x1B58F94", Length = "0x4")]
	public void Dispose()
	{
	}
}
