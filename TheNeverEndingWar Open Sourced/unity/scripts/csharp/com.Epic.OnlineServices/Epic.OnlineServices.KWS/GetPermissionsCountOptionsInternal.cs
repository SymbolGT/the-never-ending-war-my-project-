using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000521")]
internal struct GetPermissionsCountOptionsInternal : ISettable<GetPermissionsCountOptions>, IDisposable
{
	[Token(Token = "0x4000E16")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000E17")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6001607")]
	[Address(RVA = "0x1B983AC", Offset = "0x1B943AC", Length = "0x7C")]
	public void Set(ref GetPermissionsCountOptions other)
	{
	}

	[Token(Token = "0x6001608")]
	[Address(RVA = "0x1B98428", Offset = "0x1B94428", Length = "0x58")]
	public void Dispose()
	{
	}
}
