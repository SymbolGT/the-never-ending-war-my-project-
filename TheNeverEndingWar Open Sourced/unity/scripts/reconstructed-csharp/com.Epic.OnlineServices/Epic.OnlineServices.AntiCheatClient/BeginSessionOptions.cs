using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075F")]
public struct BeginSessionOptions
{
	[Token(Token = "0x17000788")]
	[field: Token(Token = "0x4001460")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001EB0")]
		[Address(RVA = "0x1BBD800", Offset = "0x1BB9800", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001EB1")]
		[Address(RVA = "0x1BBD808", Offset = "0x1BB9808", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000789")]
	[field: Token(Token = "0x4001461")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatClientMode Mode
	{
		[Token(Token = "0x6001EB2")]
		[Address(RVA = "0x1BBD810", Offset = "0x1BB9810", Length = "0x8")]
		get;
		[Token(Token = "0x6001EB3")]
		[Address(RVA = "0x1BBD818", Offset = "0x1BB9818", Length = "0x8")]
		set;
	}
}
