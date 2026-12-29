using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000615")]
internal struct RedeemEntitlementsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RedeemEntitlementsCallbackInfo>
{
	[Token(Token = "0x40010D0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40010D1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010D2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010D3")]
	[FieldOffset(Offset = "0x18")]
	private uint m_RedeemedEntitlementIdsCount;

	[Token(Token = "0x40010D4")]
	[FieldOffset(Offset = "0x1C")]
	private uint m_PreviouslyRedeemedEntitlementIdsCount;

	[Token(Token = "0x40010D5")]
	[FieldOffset(Offset = "0x20")]
	private uint m_InvalidEntitlementIdsCount;

	[Token(Token = "0x1700063B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60019DC")]
		[Address(RVA = "0x1BA8378", Offset = "0x1BA4378", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60019DD")]
	[Address(RVA = "0x1BA8380", Offset = "0x1BA4380", Length = "0xF0")]
	public void Get(out RedeemEntitlementsCallbackInfo other)
	{
		other = default;
	}
}
