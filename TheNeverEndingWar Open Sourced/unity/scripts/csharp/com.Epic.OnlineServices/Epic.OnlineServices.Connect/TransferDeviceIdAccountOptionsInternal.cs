using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E5")]
internal struct TransferDeviceIdAccountOptionsInternal : ISettable<TransferDeviceIdAccountOptions>, IDisposable
{
	[Token(Token = "0x4001269")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400126A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PrimaryLocalUserId;

	[Token(Token = "0x400126B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalDeviceUserId;

	[Token(Token = "0x400126C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ProductUserIdToPreserve;

	[Token(Token = "0x6001CD8")]
	[Address(RVA = "0x1BB67B4", Offset = "0x1BB27B4", Length = "0x9C")]
	public void Set(ref TransferDeviceIdAccountOptions other)
	{
	}

	[Token(Token = "0x6001CD9")]
	[Address(RVA = "0x1BB6850", Offset = "0x1BB2850", Length = "0x70")]
	public void Dispose()
	{
	}
}
