using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012A")]
public struct GetInviteIdByIndexOptions
{
	[Token(Token = "0x17000111")]
	[field: Token(Token = "0x400045D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000705")]
		[Address(RVA = "0x1B55CAC", Offset = "0x1B51CAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000706")]
		[Address(RVA = "0x1B55CB4", Offset = "0x1B51CB4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000112")]
	[field: Token(Token = "0x400045E")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Index
	{
		[Token(Token = "0x6000707")]
		[Address(RVA = "0x1B55CBC", Offset = "0x1B51CBC", Length = "0x8")]
		get;
		[Token(Token = "0x6000708")]
		[Address(RVA = "0x1B55CC4", Offset = "0x1B51CC4", Length = "0x8")]
		set;
	}
}
