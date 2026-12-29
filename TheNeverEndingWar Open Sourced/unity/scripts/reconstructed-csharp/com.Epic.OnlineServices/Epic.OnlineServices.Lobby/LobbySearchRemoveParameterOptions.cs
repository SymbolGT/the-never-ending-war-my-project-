using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000473")]
public struct LobbySearchRemoveParameterOptions
{
	[Token(Token = "0x1700048E")]
	[field: Token(Token = "0x4000CF1")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x60013AA")]
		[Address(RVA = "0x1B8E800", Offset = "0x1B8A800", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60013AB")]
		[Address(RVA = "0x1B8E808", Offset = "0x1B8A808", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700048F")]
	[field: Token(Token = "0x4000CF2")]
	[field: FieldOffset(Offset = "0x8")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60013AC")]
		[Address(RVA = "0x1B8E810", Offset = "0x1B8A810", Length = "0x8")]
		get;
		[Token(Token = "0x60013AD")]
		[Address(RVA = "0x1B8E818", Offset = "0x1B8A818", Length = "0x8")]
		set;
	}
}
