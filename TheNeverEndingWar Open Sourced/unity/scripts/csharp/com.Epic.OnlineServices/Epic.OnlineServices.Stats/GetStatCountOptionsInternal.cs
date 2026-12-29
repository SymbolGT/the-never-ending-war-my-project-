using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E5")]
internal struct GetStatCountOptionsInternal : ISettable<GetStatCountOptions>, IDisposable
{
	[Token(Token = "0x40003C4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003C5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600062C")]
	[Address(RVA = "0x1B52EE8", Offset = "0x1B4EEE8", Length = "0x78")]
	public void Set(ref GetStatCountOptions other)
	{
	}

	[Token(Token = "0x600062D")]
	[Address(RVA = "0x1B52F60", Offset = "0x1B4EF60", Length = "0x54")]
	public void Dispose()
	{
	}
}
