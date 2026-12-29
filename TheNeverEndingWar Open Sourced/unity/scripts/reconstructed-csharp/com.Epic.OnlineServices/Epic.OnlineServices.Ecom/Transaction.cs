using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200061B")]
public sealed class Transaction : Handle
{
	[Token(Token = "0x60019E9")]
	[Address(RVA = "0x1BA85D0", Offset = "0x1BA45D0", Length = "0x8")]
	public Transaction()
	{
	}

	[Token(Token = "0x60019EA")]
	[Address(RVA = "0x1BA85D8", Offset = "0x1BA45D8", Length = "0x8")]
	public Transaction(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60019EB")]
	[Address(RVA = "0x1BA85E0", Offset = "0x1BA45E0", Length = "0xE4")]
	public Result CopyEntitlementByIndex(ref TransactionCopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		if ((object)this != null)
		{
			TransactionCopyEntitlementByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_Ecom_Transaction_CopyEntitlementByIndex(base.InnerHandle__BackingField, ref options2, out var outEntitlement2);
			Helper.Dispose(ref options2);
			Helper.Get<EntitlementInternal, Entitlement>(outEntitlement2, out outEntitlement);
			if (outEntitlement2 != (IntPtr)0)
			{
				Bindings.EOS_Ecom_Entitlement_Release(outEntitlement2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60019EC")]
	[Address(RVA = "0x1BA86D8", Offset = "0x1BA46D8", Length = "0x88")]
	public uint GetEntitlementsCount(ref TransactionGetEntitlementsCountOptions options)
	{
		if ((object)this != null)
		{
			TransactionGetEntitlementsCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_Ecom_Transaction_GetEntitlementsCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60019ED")]
	[Address(RVA = "0x1BA876C", Offset = "0x1BA476C", Length = "0xC0")]
	public Result GetTransactionId(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(65);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Ecom_Transaction_GetTransactionId(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60019EE")]
	[Address(RVA = "0x1BA882C", Offset = "0x1BA482C", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_Ecom_Transaction_Release(base.InnerHandle__BackingField);
	}
}
