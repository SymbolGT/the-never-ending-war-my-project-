using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000432")]
public struct LobbyDetailsCopyMemberAttributeByIndexOptions
{
	[Token(Token = "0x1700044C")]
	[field: Token(Token = "0x4000C03")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60012A1")]
		[Address(RVA = "0x1B87770", Offset = "0x1B83770", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012A2")]
		[Address(RVA = "0x1B87778", Offset = "0x1B83778", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700044D")]
	[field: Token(Token = "0x4000C04")]
	[field: FieldOffset(Offset = "0x8")]
	public uint AttrIndex
	{
		[Token(Token = "0x60012A3")]
		[Address(RVA = "0x1B87780", Offset = "0x1B83780", Length = "0x8")]
		get;
		[Token(Token = "0x60012A4")]
		[Address(RVA = "0x1B87788", Offset = "0x1B83788", Length = "0x8")]
		set;
	}
}
