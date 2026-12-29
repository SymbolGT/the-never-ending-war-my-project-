using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028E")]
public struct UnregisterPlatformAudioUserOptions
{
	[Token(Token = "0x1700025B")]
	[field: Token(Token = "0x4000781")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String UserId
	{
		[Token(Token = "0x6000C2C")]
		[Address(RVA = "0x1B6E724", Offset = "0x1B6A724", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C2D")]
		[Address(RVA = "0x1B6E72C", Offset = "0x1B6A72C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
