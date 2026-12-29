using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066E")]
public struct RequestToJoinResponseReceivedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700067D")]
	[field: Token(Token = "0x4001164")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001B0E")]
		[Address(RVA = "0x1BAE764", Offset = "0x1BAA764", Length = "0x8")]
		get;
		[Token(Token = "0x6001B0F")]
		[Address(RVA = "0x1BAE76C", Offset = "0x1BAA76C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700067E")]
	[field: Token(Token = "0x4001165")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId FromUserId
	{
		[Token(Token = "0x6001B10")]
		[Address(RVA = "0x1BAE774", Offset = "0x1BAA774", Length = "0x8")]
		get;
		[Token(Token = "0x6001B11")]
		[Address(RVA = "0x1BAE77C", Offset = "0x1BAA77C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700067F")]
	[field: Token(Token = "0x4001166")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId ToUserId
	{
		[Token(Token = "0x6001B12")]
		[Address(RVA = "0x1BAE784", Offset = "0x1BAA784", Length = "0x8")]
		get;
		[Token(Token = "0x6001B13")]
		[Address(RVA = "0x1BAE78C", Offset = "0x1BAA78C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000680")]
	[field: Token(Token = "0x4001167")]
	[field: FieldOffset(Offset = "0x18")]
	public RequestToJoinResponse Response
	{
		[Token(Token = "0x6001B14")]
		[Address(RVA = "0x1BAE794", Offset = "0x1BAA794", Length = "0x8")]
		get;
		[Token(Token = "0x6001B15")]
		[Address(RVA = "0x1BAE79C", Offset = "0x1BAA79C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001B16")]
	[Address(RVA = "0x1BAE7A4", Offset = "0x1BAA7A4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001B17")]
	[Address(RVA = "0x1BAE7AC", Offset = "0x1BAA7AC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
