using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000764")]
internal struct GetModuleBuildIdOptionsInternal : ISettable<GetModuleBuildIdOptions>, IDisposable
{
	[Token(Token = "0x4001466")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001EB8")]
	[Address(RVA = "0x1BBC730", Offset = "0x1BB8730", Length = "0xC")]
	public void Set(ref GetModuleBuildIdOptions other)
	{
	}

	[Token(Token = "0x6001EB9")]
	[Address(RVA = "0x1BBD87C", Offset = "0x1BB987C", Length = "0x4")]
	public void Dispose()
	{
	}
}
