using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000536")]
public struct PermissionStatus
{
	[Token(Token = "0x17000524")]
	[field: Token(Token = "0x4000E2E")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Name
	{
		[Token(Token = "0x6001651")]
		[Address(RVA = "0x1B9AB84", Offset = "0x1B96B84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001652")]
		[Address(RVA = "0x1B9AB8C", Offset = "0x1B96B8C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000525")]
	[field: Token(Token = "0x4000E2F")]
	[field: FieldOffset(Offset = "0x8")]
	public KWSPermissionStatus Status
	{
		[Token(Token = "0x6001653")]
		[Address(RVA = "0x1B9AB94", Offset = "0x1B96B94", Length = "0x8")]
		get;
		[Token(Token = "0x6001654")]
		[Address(RVA = "0x1B9AB9C", Offset = "0x1B96B9C", Length = "0x8")]
		set;
	}
}
