using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005AC")]
internal struct CopyEntitlementByIdOptionsInternal : ISettable<CopyEntitlementByIdOptions>, IDisposable
{
	[Token(Token = "0x4000F93")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F94")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F95")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementId;

	[Token(Token = "0x6001841")]
	[Address(RVA = "0x1BA13DC", Offset = "0x1B9D3DC", Length = "0x8C")]
	public void Set(ref CopyEntitlementByIdOptions other)
	{
	}

	[Token(Token = "0x6001842")]
	[Address(RVA = "0x1BA1468", Offset = "0x1B9D468", Length = "0x64")]
	public void Dispose()
	{
	}
}
