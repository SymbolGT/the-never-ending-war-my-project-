using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000518")]
public struct CopyPermissionByIndexOptions
{
	[Token(Token = "0x17000510")]
	[field: Token(Token = "0x4000DFA")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60015E3")]
		[Address(RVA = "0x1B97EBC", Offset = "0x1B93EBC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015E4")]
		[Address(RVA = "0x1B97EC4", Offset = "0x1B93EC4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000511")]
	[field: Token(Token = "0x4000DFB")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Index
	{
		[Token(Token = "0x60015E5")]
		[Address(RVA = "0x1B97ECC", Offset = "0x1B93ECC", Length = "0x8")]
		get;
		[Token(Token = "0x60015E6")]
		[Address(RVA = "0x1B97ED4", Offset = "0x1B93ED4", Length = "0x8")]
		set;
	}
}
