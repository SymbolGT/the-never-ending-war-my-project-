using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D2")]
internal struct GetPlayerSanctionCountOptionsInternal : ISettable<GetPlayerSanctionCountOptions>, IDisposable
{
	[Token(Token = "0x40005D7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005D8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600096A")]
	[Address(RVA = "0x1B614FC", Offset = "0x1B5D4FC", Length = "0x7C")]
	public void Set(ref GetPlayerSanctionCountOptions other)
	{
	}

	[Token(Token = "0x600096B")]
	[Address(RVA = "0x1B61578", Offset = "0x1B5D578", Length = "0x58")]
	public void Dispose()
	{
	}
}
