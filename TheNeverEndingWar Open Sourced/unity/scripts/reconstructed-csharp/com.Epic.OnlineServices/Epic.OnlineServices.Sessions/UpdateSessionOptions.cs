using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C6")]
public struct UpdateSessionOptions
{
	[Token(Token = "0x1700019B")]
	[field: Token(Token = "0x40005C0")]
	[field: FieldOffset(Offset = "0x0")]
	public SessionModification SessionModificationHandle
	{
		[Token(Token = "0x6000942")]
		[Address(RVA = "0x1B60CB4", Offset = "0x1B5CCB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000943")]
		[Address(RVA = "0x1B60CBC", Offset = "0x1B5CCBC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
