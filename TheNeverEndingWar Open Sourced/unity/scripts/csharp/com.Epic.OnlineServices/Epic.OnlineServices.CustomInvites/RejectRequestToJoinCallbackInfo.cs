using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000667")]
public struct RejectRequestToJoinCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000672")]
	[field: Token(Token = "0x400114E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001AF2")]
		[Address(RVA = "0x1BAE448", Offset = "0x1BAA448", Length = "0x8")]
		get;
		[Token(Token = "0x6001AF3")]
		[Address(RVA = "0x1BAE450", Offset = "0x1BAA450", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000673")]
	[field: Token(Token = "0x400114F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001AF4")]
		[Address(RVA = "0x1BAE458", Offset = "0x1BAA458", Length = "0x8")]
		get;
		[Token(Token = "0x6001AF5")]
		[Address(RVA = "0x1BAE460", Offset = "0x1BAA460", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000674")]
	[field: Token(Token = "0x4001150")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AF6")]
		[Address(RVA = "0x1BAE468", Offset = "0x1BAA468", Length = "0x8")]
		get;
		[Token(Token = "0x6001AF7")]
		[Address(RVA = "0x1BAE470", Offset = "0x1BAA470", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000675")]
	[field: Token(Token = "0x4001151")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001AF8")]
		[Address(RVA = "0x1BAE478", Offset = "0x1BAA478", Length = "0x8")]
		get;
		[Token(Token = "0x6001AF9")]
		[Address(RVA = "0x1BAE480", Offset = "0x1BAA480", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001AFA")]
	[Address(RVA = "0x1BAE488", Offset = "0x1BAA488", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001AFB")]
	[Address(RVA = "0x1BAE490", Offset = "0x1BAA490", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
