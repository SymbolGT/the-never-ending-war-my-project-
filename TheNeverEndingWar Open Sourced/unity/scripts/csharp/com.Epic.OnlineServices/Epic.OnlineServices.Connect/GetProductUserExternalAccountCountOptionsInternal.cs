using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A0")]
internal struct GetProductUserExternalAccountCountOptionsInternal : ISettable<GetProductUserExternalAccountCountOptions>, IDisposable
{
	[Token(Token = "0x4001200")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001201")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6001BD5")]
	[Address(RVA = "0x1BB1A08", Offset = "0x1BADA08", Length = "0x7C")]
	public void Set(ref GetProductUserExternalAccountCountOptions other)
	{
	}

	[Token(Token = "0x6001BD6")]
	[Address(RVA = "0x1BB1A84", Offset = "0x1BADA84", Length = "0x58")]
	public void Dispose()
	{
	}
}
