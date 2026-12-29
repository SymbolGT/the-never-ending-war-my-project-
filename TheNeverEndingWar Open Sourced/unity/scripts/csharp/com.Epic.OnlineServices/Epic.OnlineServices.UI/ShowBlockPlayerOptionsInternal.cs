using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A3")]
internal struct ShowBlockPlayerOptionsInternal : ISettable<ShowBlockPlayerOptions>, IDisposable
{
	[Token(Token = "0x4000306")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000307")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000308")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1B4D9DC", Offset = "0x1B499DC", Length = "0x84")]
	public void Set(ref ShowBlockPlayerOptions other)
	{
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x1B4DA60", Offset = "0x1B49A60", Length = "0x5C")]
	public void Dispose()
	{
	}
}
