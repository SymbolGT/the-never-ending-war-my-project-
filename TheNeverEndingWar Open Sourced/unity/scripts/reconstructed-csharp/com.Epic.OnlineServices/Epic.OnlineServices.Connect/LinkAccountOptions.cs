using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A7")]
public struct LinkAccountOptions
{
	[Token(Token = "0x170006C4")]
	[field: Token(Token = "0x4001214")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BF0")]
		[Address(RVA = "0x1BB1F10", Offset = "0x1BADF10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BF1")]
		[Address(RVA = "0x1BB1F18", Offset = "0x1BADF18", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006C5")]
	[field: Token(Token = "0x4001215")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x6001BF2")]
		[Address(RVA = "0x1BB1F20", Offset = "0x1BADF20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BF3")]
		[Address(RVA = "0x1BB1F28", Offset = "0x1BADF28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
