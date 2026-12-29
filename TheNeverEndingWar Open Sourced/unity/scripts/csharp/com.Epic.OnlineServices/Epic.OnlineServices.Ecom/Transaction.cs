using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x60019EB")]
	[Address(RVA = "0x1BA85E0", Offset = "0x1BA45E0", Length = "0xE4")]
	public Result CopyEntitlementByIndex(ref TransactionCopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
	{
		outEntitlement = null;
		return Result.Success;
	}

	[Token(Token = "0x60019EC")]
	[Address(RVA = "0x1BA86D8", Offset = "0x1BA46D8", Length = "0x88")]
	public uint GetEntitlementsCount(ref TransactionGetEntitlementsCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x60019ED")]
	[Address(RVA = "0x1BA876C", Offset = "0x1BA476C", Length = "0xC0")]
	public Result GetTransactionId(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x60019EE")]
	[Address(RVA = "0x1BA882C", Offset = "0x1BA482C", Length = "0x18")]
	public void Release()
	{
	}
}
