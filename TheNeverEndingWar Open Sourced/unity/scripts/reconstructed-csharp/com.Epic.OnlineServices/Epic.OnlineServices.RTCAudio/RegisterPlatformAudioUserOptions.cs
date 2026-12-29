using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000280")]
public struct RegisterPlatformAudioUserOptions
{
	[Token(Token = "0x1700024A")]
	[field: Token(Token = "0x4000758")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String UserId
	{
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x1B6E00C", Offset = "0x1B6A00C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x1B6E014", Offset = "0x1B6A014", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
