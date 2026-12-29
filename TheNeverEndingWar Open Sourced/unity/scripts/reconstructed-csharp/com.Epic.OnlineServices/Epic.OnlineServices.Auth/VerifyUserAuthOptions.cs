using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x200080A")]
public struct VerifyUserAuthOptions
{
	[Token(Token = "0x17000855")]
	public unsafe Token? AuthToken
	{
		[CompilerGenerated]
		[Token(Token = "0x6002182")]
		[Address(RVA = "0x1BC8488", Offset = "0x1BC4488", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			Token? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002183")]
		[Address(RVA = "0x1BC8498", Offset = "0x1BC4498", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}
}
