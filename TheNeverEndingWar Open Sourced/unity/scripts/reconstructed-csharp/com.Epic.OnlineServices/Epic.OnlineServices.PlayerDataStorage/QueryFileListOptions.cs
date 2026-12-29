using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038D")]
public struct QueryFileListOptions
{
	[Token(Token = "0x1700037C")]
	[field: Token(Token = "0x4000A12")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600102B")]
		[Address(RVA = "0x1B7FBD8", Offset = "0x1B7BBD8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600102C")]
		[Address(RVA = "0x1B7FBE0", Offset = "0x1B7BBE0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
