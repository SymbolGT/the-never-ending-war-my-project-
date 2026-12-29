using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D1")]
public struct GetPlayerSanctionCountOptions
{
	[Token(Token = "0x170001A6")]
	[field: Token(Token = "0x40005D6")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x1B614EC", Offset = "0x1B5D4EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x1B614F4", Offset = "0x1B5D4F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
