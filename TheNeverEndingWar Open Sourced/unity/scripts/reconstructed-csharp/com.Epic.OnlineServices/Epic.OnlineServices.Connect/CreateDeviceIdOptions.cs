using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200068F")]
public struct CreateDeviceIdOptions
{
	[Token(Token = "0x170006A7")]
	[field: Token(Token = "0x40011D7")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String DeviceModel
	{
		[Token(Token = "0x6001B9E")]
		[Address(RVA = "0x1BB1258", Offset = "0x1BAD258", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B9F")]
		[Address(RVA = "0x1BB1260", Offset = "0x1BAD260", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
