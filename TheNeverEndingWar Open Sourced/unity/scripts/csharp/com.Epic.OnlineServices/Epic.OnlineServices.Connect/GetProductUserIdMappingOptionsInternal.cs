using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A2")]
internal struct GetProductUserIdMappingOptionsInternal : ISettable<GetProductUserIdMappingOptions>, IDisposable
{
	[Token(Token = "0x4001205")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001206")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001207")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x4001208")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetProductUserId;

	[Token(Token = "0x6001BDD")]
	[Address(RVA = "0x1BB1B0C", Offset = "0x1BADB0C", Length = "0x94")]
	public void Set(ref GetProductUserIdMappingOptions other)
	{
	}

	[Token(Token = "0x6001BDE")]
	[Address(RVA = "0x1BB1BA0", Offset = "0x1BADBA0", Length = "0x64")]
	public void Dispose()
	{
	}
}
