using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002A8")]
public struct CopyUserTokenByUserIdOptions
{
	[Token(Token = "0x17000290")]
	[field: Token(Token = "0x40007E9")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000CB0")]
		[Address(RVA = "0x1B6F760", Offset = "0x1B6B760", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CB1")]
		[Address(RVA = "0x1B6F768", Offset = "0x1B6B768", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000291")]
	[field: Token(Token = "0x40007EA")]
	[field: FieldOffset(Offset = "0x8")]
	public uint QueryId
	{
		[Token(Token = "0x6000CB2")]
		[Address(RVA = "0x1B6F770", Offset = "0x1B6B770", Length = "0x8")]
		get;
		[Token(Token = "0x6000CB3")]
		[Address(RVA = "0x1B6F778", Offset = "0x1B6B778", Length = "0x8")]
		set;
	}
}
