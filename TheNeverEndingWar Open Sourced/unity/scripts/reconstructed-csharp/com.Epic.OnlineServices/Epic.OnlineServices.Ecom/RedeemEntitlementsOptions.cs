using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000616")]
public struct RedeemEntitlementsOptions
{
	[Token(Token = "0x1700063C")]
	[field: Token(Token = "0x40010D6")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019DE")]
		[Address(RVA = "0x1BA8470", Offset = "0x1BA4470", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019DF")]
		[Address(RVA = "0x1BA8478", Offset = "0x1BA4478", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700063D")]
	[field: Token(Token = "0x40010D7")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] EntitlementIds
	{
		[Token(Token = "0x60019E0")]
		[Address(RVA = "0x1BA8480", Offset = "0x1BA4480", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019E1")]
		[Address(RVA = "0x1BA8488", Offset = "0x1BA4488", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
