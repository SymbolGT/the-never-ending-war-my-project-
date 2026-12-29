using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002A9")]
internal struct CopyUserTokenByUserIdOptionsInternal : ISettable<CopyUserTokenByUserIdOptions>, IDisposable
{
	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0x10")]
	private uint m_QueryId;

	[Token(Token = "0x6000CB4")]
	[Address(RVA = "0x1B6F780", Offset = "0x1B6B780", Length = "0x88")]
	public void Set(ref CopyUserTokenByUserIdOptions other)
	{
	}

	[Token(Token = "0x6000CB5")]
	[Address(RVA = "0x1B6F808", Offset = "0x1B6B808", Length = "0x58")]
	public void Dispose()
	{
	}
}
