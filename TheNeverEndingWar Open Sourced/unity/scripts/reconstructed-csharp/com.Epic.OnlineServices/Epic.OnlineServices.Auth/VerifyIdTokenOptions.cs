using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000806")]
public struct VerifyIdTokenOptions
{
	[Token(Token = "0x17000851")]
	[field: Token(Token = "0x400165D")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe IdToken? IdToken
	{
		[CompilerGenerated]
		[Token(Token = "0x6002176")]
		[Address(RVA = "0x1BC8260", Offset = "0x1BC4260", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.VerifyIdTokenOptions)+10]
			_ = 0;
			return (IdToken?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002177")]
		[Address(RVA = "0x1BC8274", Offset = "0x1BC4274", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.IdToken>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
