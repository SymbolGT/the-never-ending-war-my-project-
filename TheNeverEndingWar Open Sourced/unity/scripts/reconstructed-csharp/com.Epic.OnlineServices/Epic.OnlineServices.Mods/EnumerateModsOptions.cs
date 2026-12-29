using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A3")]
public struct EnumerateModsOptions
{
	[Token(Token = "0x170003A6")]
	[field: Token(Token = "0x4000A6B")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001093")]
		[Address(RVA = "0x1B80650", Offset = "0x1B7C650", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001094")]
		[Address(RVA = "0x1B80658", Offset = "0x1B7C658", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003A7")]
	[field: Token(Token = "0x4000A6C")]
	[field: FieldOffset(Offset = "0x8")]
	public ModEnumerationType Type
	{
		[Token(Token = "0x6001095")]
		[Address(RVA = "0x1B80660", Offset = "0x1B7C660", Length = "0x8")]
		get;
		[Token(Token = "0x6001096")]
		[Address(RVA = "0x1B80668", Offset = "0x1B7C668", Length = "0x8")]
		set;
	}
}
