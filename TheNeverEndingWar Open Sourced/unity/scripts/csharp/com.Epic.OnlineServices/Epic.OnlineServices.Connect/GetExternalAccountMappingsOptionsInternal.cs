using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069E")]
internal struct GetExternalAccountMappingsOptionsInternal : ISettable<GetExternalAccountMappingsOptions>, IDisposable
{
	[Token(Token = "0x40011FB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011FC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40011FD")]
	[FieldOffset(Offset = "0x10")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x40011FE")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetExternalUserId;

	[Token(Token = "0x6001BD1")]
	[Address(RVA = "0x1BB1900", Offset = "0x1BAD900", Length = "0x94")]
	public void Set(ref GetExternalAccountMappingsOptions other)
	{
	}

	[Token(Token = "0x6001BD2")]
	[Address(RVA = "0x1BB1994", Offset = "0x1BAD994", Length = "0x64")]
	public void Dispose()
	{
	}
}
