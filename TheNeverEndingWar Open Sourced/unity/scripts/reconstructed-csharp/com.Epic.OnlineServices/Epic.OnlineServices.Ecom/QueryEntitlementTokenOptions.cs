using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FE")]
public struct QueryEntitlementTokenOptions
{
	[Token(Token = "0x1700060E")]
	[field: Token(Token = "0x4001079")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600196A")]
		[Address(RVA = "0x1BA78A8", Offset = "0x1BA38A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600196B")]
		[Address(RVA = "0x1BA78B0", Offset = "0x1BA38B0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700060F")]
	[field: Token(Token = "0x400107A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] EntitlementNames
	{
		[Token(Token = "0x600196C")]
		[Address(RVA = "0x1BA78B8", Offset = "0x1BA38B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600196D")]
		[Address(RVA = "0x1BA78C0", Offset = "0x1BA38C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
