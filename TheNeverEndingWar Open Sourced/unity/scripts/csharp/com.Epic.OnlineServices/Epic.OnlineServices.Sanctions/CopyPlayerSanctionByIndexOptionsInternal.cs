using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001C9")]
internal struct CopyPlayerSanctionByIndexOptionsInternal : ISettable<CopyPlayerSanctionByIndexOptions>, IDisposable
{
	[Token(Token = "0x40005C5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005C6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40005C7")]
	[FieldOffset(Offset = "0x10")]
	private uint m_SanctionIndex;

	[Token(Token = "0x600094A")]
	[Address(RVA = "0x1B60D3C", Offset = "0x1B5CD3C", Length = "0x88")]
	public void Set(ref CopyPlayerSanctionByIndexOptions other)
	{
	}

	[Token(Token = "0x600094B")]
	[Address(RVA = "0x1B60DC4", Offset = "0x1B5CDC4", Length = "0x58")]
	public void Dispose()
	{
	}
}
