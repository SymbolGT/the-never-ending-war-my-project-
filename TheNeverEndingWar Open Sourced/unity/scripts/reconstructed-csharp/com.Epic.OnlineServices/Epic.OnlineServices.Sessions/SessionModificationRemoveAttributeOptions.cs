using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000193")]
public struct SessionModificationRemoveAttributeOptions
{
	[Token(Token = "0x17000176")]
	[field: Token(Token = "0x4000524")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000893")]
		[Address(RVA = "0x1B5CDA8", Offset = "0x1B58DA8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000894")]
		[Address(RVA = "0x1B5CDB0", Offset = "0x1B58DB0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
