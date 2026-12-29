using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000359")]
public struct DeleteCacheOptions
{
	[Token(Token = "0x1700034F")]
	[field: Token(Token = "0x40009B0")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F5C")]
		[Address(RVA = "0x1B7AE0C", Offset = "0x1B76E0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F5D")]
		[Address(RVA = "0x1B7AE14", Offset = "0x1B76E14", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
