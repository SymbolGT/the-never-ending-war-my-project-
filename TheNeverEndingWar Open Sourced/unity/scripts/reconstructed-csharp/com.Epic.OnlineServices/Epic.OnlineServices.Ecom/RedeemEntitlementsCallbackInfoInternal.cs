using System;
using System.Runtime.CompilerServices;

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
			return m_ClientData;
		}
	}

	[Token(Token = "0x60019DD")]
	[Address(RVA = "0x1BA8380", Offset = "0x1BA4380", Length = "0xF0")]
	public unsafe void Get(out RedeemEntitlementsCallbackInfo other)
	{
		other.InvalidEntitlementIdsCount__BackingField = 0u;
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		_ = m_RedeemedEntitlementIdsCount;
		_ = m_PreviouslyRedeemedEntitlementIdsCount;
		_ = m_InvalidEntitlementIdsCount;
	}
}
