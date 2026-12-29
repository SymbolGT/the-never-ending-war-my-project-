using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079F")]
public struct ClientCredentials
{
	[Token(Token = "0x170007C6")]
	[field: Token(Token = "0x4001502")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String ClientId
	{
		[Token(Token = "0x6001FBC")]
		[Address(RVA = "0x1BC1C4C", Offset = "0x1BBDC4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FBD")]
		[Address(RVA = "0x1BC1C54", Offset = "0x1BBDC54", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007C7")]
	[field: Token(Token = "0x4001503")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ClientSecret
	{
		[Token(Token = "0x6001FBE")]
		[Address(RVA = "0x1BC1C5C", Offset = "0x1BBDC5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FBF")]
		[Address(RVA = "0x1BC1C64", Offset = "0x1BBDC64", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
