using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000444")]
public struct LobbyDetailsMemberInfo
{
	[Token(Token = "0x17000460")]
	[field: Token(Token = "0x4000C35")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x60012DA")]
		[Address(RVA = "0x1B87C20", Offset = "0x1B83C20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012DB")]
		[Address(RVA = "0x1B87C28", Offset = "0x1B83C28", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000461")]
	[field: Token(Token = "0x4000C36")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Platform
	{
		[Token(Token = "0x60012DC")]
		[Address(RVA = "0x1B87C30", Offset = "0x1B83C30", Length = "0x8")]
		get;
		[Token(Token = "0x60012DD")]
		[Address(RVA = "0x1B87C38", Offset = "0x1B83C38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000462")]
	[field: Token(Token = "0x4000C37")]
	[field: FieldOffset(Offset = "0xC")]
	public bool AllowsCrossplay
	{
		[Token(Token = "0x60012DE")]
		[Address(RVA = "0x1B87C40", Offset = "0x1B83C40", Length = "0x8")]
		get;
		[Token(Token = "0x60012DF")]
		[Address(RVA = "0x1B87C48", Offset = "0x1B83C48", Length = "0x8")]
		set;
	}
}
