using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A5")]
internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>
{
	[Token(Token = "0x4000F79")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000F7A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000F7B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F7C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TransactionId;

	[Token(Token = "0x4000F7D")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_CTCToken;

	[Token(Token = "0x4000F7E")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_CTCTokenType;

	[Token(Token = "0x4000F7F")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_CatalogRegion;

	[Token(Token = "0x170005BD")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600182D")]
		[Address(RVA = "0x1BA0FF8", Offset = "0x1B9CFF8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600182E")]
	[Address(RVA = "0x1BA1000", Offset = "0x1B9D000", Length = "0x164")]
	public void Get(out CheckoutCallbackInfo other)
	{
		other = default;
	}
}
