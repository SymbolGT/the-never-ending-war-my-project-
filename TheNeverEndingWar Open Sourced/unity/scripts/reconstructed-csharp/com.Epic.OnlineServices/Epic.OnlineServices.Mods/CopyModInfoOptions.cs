using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x200039F")]
public struct CopyModInfoOptions
{
	[Token(Token = "0x1700039F")]
	[field: Token(Token = "0x4000A5E")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001081")]
		[Address(RVA = "0x1B80404", Offset = "0x1B7C404", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001082")]
		[Address(RVA = "0x1B8040C", Offset = "0x1B7C40C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003A0")]
	[field: Token(Token = "0x4000A5F")]
	[field: FieldOffset(Offset = "0x8")]
	public ModEnumerationType Type
	{
		[Token(Token = "0x6001083")]
		[Address(RVA = "0x1B80414", Offset = "0x1B7C414", Length = "0x8")]
		get;
		[Token(Token = "0x6001084")]
		[Address(RVA = "0x1B8041C", Offset = "0x1B7C41C", Length = "0x8")]
		set;
	}
}
