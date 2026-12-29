using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000605")]
internal struct QueryOffersCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOffersCallbackInfo>
{
	[Token(Token = "0x4001092")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001093")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001094")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700061B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600198C")]
		[Address(RVA = "0x1BA7B68", Offset = "0x1BA3B68", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600198D")]
	[Address(RVA = "0x1BA7B70", Offset = "0x1BA3B70", Length = "0xD4")]
	public void Get(out QueryOffersCallbackInfo other)
	{
		other = default;
	}
}
