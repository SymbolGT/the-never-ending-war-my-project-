using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BE")]
public struct UnregisterPlayersCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700018F")]
	[field: Token(Token = "0x40005A8")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x1B60940", Offset = "0x1B5C940", Length = "0x8")]
		get;
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x1B60948", Offset = "0x1B5C948", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000190")]
	[field: Token(Token = "0x40005A9")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x1B60950", Offset = "0x1B5C950", Length = "0x8")]
		get;
		[Token(Token = "0x6000925")]
		[Address(RVA = "0x1B60958", Offset = "0x1B5C958", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000191")]
	[field: Token(Token = "0x40005AA")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId[] UnregisteredPlayers
	{
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x1B60960", Offset = "0x1B5C960", Length = "0x8")]
		get;
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x1B60968", Offset = "0x1B5C968", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000928")]
	[Address(RVA = "0x1B60970", Offset = "0x1B5C970", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000929")]
	[Address(RVA = "0x1B60978", Offset = "0x1B5C978", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
