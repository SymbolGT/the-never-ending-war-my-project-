using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038A")]
internal struct QueryFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileCallbackInfo>
{
	[Token(Token = "0x4000A07")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000A08")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000A09")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x17000376")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600101D")]
		[Address(RVA = "0x1B7F9B0", Offset = "0x1B7B9B0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600101E")]
	[Address(RVA = "0x1B7F9B8", Offset = "0x1B7B9B8", Length = "0xD4")]
	public void Get(out QueryFileCallbackInfo other)
	{
		other = default;
	}
}
