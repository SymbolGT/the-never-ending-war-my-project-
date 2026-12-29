using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200045D")]
public struct LobbyModificationSetBucketIdOptions
{
	[Token(Token = "0x17000484")]
	[field: Token(Token = "0x4000CD2")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String BucketId
	{
		[Token(Token = "0x6001373")]
		[Address(RVA = "0x1B8D878", Offset = "0x1B89878", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001374")]
		[Address(RVA = "0x1B8D880", Offset = "0x1B89880", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
