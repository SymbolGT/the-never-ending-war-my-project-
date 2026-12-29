using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000611")]
internal struct QueryOwnershipTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipTokenCallbackInfo>
{
	[Token(Token = "0x40010BE")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40010BF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010C0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010C1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_OwnershipToken;

	[Token(Token = "0x17000631")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60019C4")]
		[Address(RVA = "0x1BA8154", Offset = "0x1BA4154", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60019C5")]
	[Address(RVA = "0x1BA815C", Offset = "0x1BA415C", Length = "0xF4")]
	public void Get(out QueryOwnershipTokenCallbackInfo other)
	{
		other = default;
	}
}
