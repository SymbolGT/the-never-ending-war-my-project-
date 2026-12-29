using System;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002A7")]
internal struct CopyUserTokenByIndexOptionsInternal : ISettable<CopyUserTokenByIndexOptions>, IDisposable
{
	[Token(Token = "0x40007E6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007E7")]
	[FieldOffset(Offset = "0x4")]
	private uint m_UserTokenIndex;

	[Token(Token = "0x40007E8")]
	[FieldOffset(Offset = "0x8")]
	private uint m_QueryId;

	[Token(Token = "0x6000CAE")]
	[Address(RVA = "0x1B6F740", Offset = "0x1B6B740", Length = "0x1C")]
	public void Set(ref CopyUserTokenByIndexOptions other)
	{
		m_ApiVersion = 2;
		m_UserTokenIndex = other.UserTokenIndex__BackingField;
		m_QueryId = other.QueryId__BackingField;
	}

	[Token(Token = "0x6000CAF")]
	[Address(RVA = "0x1B6F75C", Offset = "0x1B6B75C", Length = "0x4")]
	public void Dispose()
	{
	}
}
