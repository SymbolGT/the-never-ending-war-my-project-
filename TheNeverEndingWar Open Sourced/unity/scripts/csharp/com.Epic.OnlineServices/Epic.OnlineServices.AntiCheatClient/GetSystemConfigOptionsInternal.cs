using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200076A")]
internal struct GetSystemConfigOptionsInternal : ISettable<GetSystemConfigOptions>, IDisposable
{
	[Token(Token = "0x400146F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001EC4")]
	[Address(RVA = "0x1BBC9A4", Offset = "0x1BB89A4", Length = "0xC")]
	public void Set(ref GetSystemConfigOptions other)
	{
	}

	[Token(Token = "0x6001EC5")]
	[Address(RVA = "0x1BBD8B8", Offset = "0x1BB98B8", Length = "0x4")]
	public void Dispose()
	{
	}
}
