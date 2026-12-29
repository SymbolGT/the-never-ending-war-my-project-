using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000282")]
public struct RegisterPlatformUserOptions
{
	[Token(Token = "0x1700024B")]
	[field: Token(Token = "0x400075B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String PlatformUserId
	{
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x1B6E074", Offset = "0x1B6A074", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x1B6E07C", Offset = "0x1B6A07C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
