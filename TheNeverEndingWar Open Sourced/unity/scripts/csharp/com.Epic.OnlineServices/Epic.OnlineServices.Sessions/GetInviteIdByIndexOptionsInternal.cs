using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012B")]
internal struct GetInviteIdByIndexOptionsInternal : ISettable<GetInviteIdByIndexOptions>, IDisposable
{
	[Token(Token = "0x400045F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000460")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000461")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Index;

	[Token(Token = "0x6000709")]
	[Address(RVA = "0x1B55CCC", Offset = "0x1B51CCC", Length = "0x84")]
	public void Set(ref GetInviteIdByIndexOptions other)
	{
	}

	[Token(Token = "0x600070A")]
	[Address(RVA = "0x1B55D50", Offset = "0x1B51D50", Length = "0x54")]
	public void Dispose()
	{
	}
}
