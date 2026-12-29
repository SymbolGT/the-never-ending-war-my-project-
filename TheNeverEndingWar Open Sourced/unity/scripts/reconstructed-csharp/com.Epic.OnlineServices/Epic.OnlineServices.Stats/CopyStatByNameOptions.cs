using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E2")]
public struct CopyStatByNameOptions
{
	[Token(Token = "0x170000D1")]
	[field: Token(Token = "0x40003BE")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x1B52DD8", Offset = "0x1B4EDD8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x1B52DE0", Offset = "0x1B4EDE0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D2")]
	[field: Token(Token = "0x40003BF")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Name
	{
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x1B52DE8", Offset = "0x1B4EDE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000627")]
		[Address(RVA = "0x1B52DF0", Offset = "0x1B4EDF0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
