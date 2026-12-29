using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000747")]
public struct RegisterEventParamDef
{
	[Token(Token = "0x1700077E")]
	[field: Token(Token = "0x4001410")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String ParamName
	{
		[Token(Token = "0x6001E6A")]
		[Address(RVA = "0x1BBB5EC", Offset = "0x1BB75EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001E6B")]
		[Address(RVA = "0x1BBB5F4", Offset = "0x1BB75F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700077F")]
	[field: Token(Token = "0x4001411")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatCommonEventParamType ParamType
	{
		[Token(Token = "0x6001E6C")]
		[Address(RVA = "0x1BBB5FC", Offset = "0x1BB75FC", Length = "0x8")]
		get;
		[Token(Token = "0x6001E6D")]
		[Address(RVA = "0x1BBB604", Offset = "0x1BB7604", Length = "0x8")]
		set;
	}
}
