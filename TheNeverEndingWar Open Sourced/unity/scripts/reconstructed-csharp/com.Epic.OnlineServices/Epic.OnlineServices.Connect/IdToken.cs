using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A3")]
public struct IdToken
{
	[Token(Token = "0x170006BE")]
	[field: Token(Token = "0x4001209")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId ProductUserId
	{
		[Token(Token = "0x6001BDF")]
		[Address(RVA = "0x1BB1C04", Offset = "0x1BADC04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BE0")]
		[Address(RVA = "0x1BB1C0C", Offset = "0x1BADC0C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006BF")]
	[field: Token(Token = "0x400120A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String JsonWebToken
	{
		[Token(Token = "0x6001BE1")]
		[Address(RVA = "0x1BB1C14", Offset = "0x1BADC14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BE2")]
		[Address(RVA = "0x1BB1C1C", Offset = "0x1BADC1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
