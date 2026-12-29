using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005CB")]
public struct GetEntitlementsByNameCountOptions
{
	[Token(Token = "0x170005EB")]
	[field: Token(Token = "0x400102E")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018CC")]
		[Address(RVA = "0x1BA5254", Offset = "0x1BA1254", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018CD")]
		[Address(RVA = "0x1BA525C", Offset = "0x1BA125C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005EC")]
	[field: Token(Token = "0x400102F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String EntitlementName
	{
		[Token(Token = "0x60018CE")]
		[Address(RVA = "0x1BA5264", Offset = "0x1BA1264", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018CF")]
		[Address(RVA = "0x1BA526C", Offset = "0x1BA126C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
