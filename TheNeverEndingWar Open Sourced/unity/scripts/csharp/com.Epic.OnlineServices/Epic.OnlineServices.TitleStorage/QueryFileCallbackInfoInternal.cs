using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D0")]
internal struct QueryFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileCallbackInfo>
{
	[Token(Token = "0x400036F")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000370")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x170000B4")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x1B51944", Offset = "0x1B4D944", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60005CE")]
	[Address(RVA = "0x1B5194C", Offset = "0x1B4D94C", Length = "0xD0")]
	public void Get(out QueryFileCallbackInfo other)
	{
		other = default;
	}
}
