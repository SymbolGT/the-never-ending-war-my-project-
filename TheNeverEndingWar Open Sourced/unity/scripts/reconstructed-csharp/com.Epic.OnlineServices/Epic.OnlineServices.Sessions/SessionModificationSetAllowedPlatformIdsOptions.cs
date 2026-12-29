using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000195")]
public struct SessionModificationSetAllowedPlatformIdsOptions
{
	[Token(Token = "0x17000177")]
	[field: Token(Token = "0x4000527")]
	[field: FieldOffset(Offset = "0x0")]
	public uint[] AllowedPlatformIds
	{
		[Token(Token = "0x6000897")]
		[Address(RVA = "0x1B5CE10", Offset = "0x1B58E10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000898")]
		[Address(RVA = "0x1B5CE18", Offset = "0x1B58E18", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
