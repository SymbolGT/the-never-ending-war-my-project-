using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A4")]
internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
{
	[Token(Token = "0x400120B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400120C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x400120D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_JsonWebToken;

	[Token(Token = "0x6001BE3")]
	[Address(RVA = "0x1BB1C24", Offset = "0x1BADC24", Length = "0xC8")]
	public void Get(out IdToken other)
	{
		other = default;
	}

	[Token(Token = "0x6001BE4")]
	[Address(RVA = "0x1BB1CEC", Offset = "0x1BADCEC", Length = "0x8C")]
	public void Set(ref IdToken other)
	{
	}

	[Token(Token = "0x6001BE5")]
	[Address(RVA = "0x1BB1D78", Offset = "0x1BADD78", Length = "0x64")]
	public void Dispose()
	{
	}
}
