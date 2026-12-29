using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000290")]
public struct UnregisterPlatformUserOptions
{
	[Token(Token = "0x1700025C")]
	[field: Token(Token = "0x4000784")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String PlatformUserId
	{
		[Token(Token = "0x6000C30")]
		[Address(RVA = "0x1B6E808", Offset = "0x1B6A808", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C31")]
		[Address(RVA = "0x1B6E810", Offset = "0x1B6A810", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
