using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E0")]
public struct CopyStatByIndexOptions
{
	[Token(Token = "0x170000CF")]
	[field: Token(Token = "0x40003B9")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x1B52CE0", Offset = "0x1B4ECE0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x1B52CE8", Offset = "0x1B4ECE8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D0")]
	[field: Token(Token = "0x40003BA")]
	[field: FieldOffset(Offset = "0x8")]
	public uint StatIndex
	{
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x1B52CF0", Offset = "0x1B4ECF0", Length = "0x8")]
		get;
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x1B52CF8", Offset = "0x1B4ECF8", Length = "0x8")]
		set;
	}
}
