using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EE")]
public struct VerifyIdTokenOptions
{
	[Token(Token = "0x1700070D")]
	[field: Token(Token = "0x4001293")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe IdToken? IdToken
	{
		[CompilerGenerated]
		[Token(Token = "0x6001D0A")]
		[Address(RVA = "0x1BB6ECC", Offset = "0x1BB2ECC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Connect.VerifyIdTokenOptions)+10]
			_ = 0;
			return (IdToken?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001D0B")]
		[Address(RVA = "0x1BB6EE0", Offset = "0x1BB2EE0", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Connect.IdToken>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
