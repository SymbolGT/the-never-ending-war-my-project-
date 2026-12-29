using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000404")]
public struct GetInviteIdByIndexOptions
{
	[Token(Token = "0x17000405")]
	[field: Token(Token = "0x4000B77")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60011D9")]
		[Address(RVA = "0x1B853E8", Offset = "0x1B813E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011DA")]
		[Address(RVA = "0x1B853F0", Offset = "0x1B813F0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000406")]
	[field: Token(Token = "0x4000B78")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Index
	{
		[Token(Token = "0x60011DB")]
		[Address(RVA = "0x1B853F8", Offset = "0x1B813F8", Length = "0x8")]
		get;
		[Token(Token = "0x60011DC")]
		[Address(RVA = "0x1B85400", Offset = "0x1B81400", Length = "0x8")]
		set;
	}
}
