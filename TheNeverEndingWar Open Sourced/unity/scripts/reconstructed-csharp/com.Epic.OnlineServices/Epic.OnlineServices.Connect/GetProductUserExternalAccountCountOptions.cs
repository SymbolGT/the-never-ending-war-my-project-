using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069F")]
public struct GetProductUserExternalAccountCountOptions
{
	[Token(Token = "0x170006BA")]
	[field: Token(Token = "0x40011FF")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001BD3")]
		[Address(RVA = "0x1BB19F8", Offset = "0x1BAD9F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BD4")]
		[Address(RVA = "0x1BB1A00", Offset = "0x1BADA00", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
