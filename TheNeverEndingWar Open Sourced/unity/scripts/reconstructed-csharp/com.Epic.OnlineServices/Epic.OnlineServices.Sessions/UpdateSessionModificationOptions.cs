using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C4")]
public struct UpdateSessionModificationOptions
{
	[Token(Token = "0x1700019A")]
	[field: Token(Token = "0x40005BD")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x600093E")]
		[Address(RVA = "0x1B60C4C", Offset = "0x1B5CC4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x1B60C54", Offset = "0x1B5CC54", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
