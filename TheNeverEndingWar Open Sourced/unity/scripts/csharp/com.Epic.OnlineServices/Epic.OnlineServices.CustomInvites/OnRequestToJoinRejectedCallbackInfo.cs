using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000659")]
public struct OnRequestToJoinRejectedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700066A")]
	[field: Token(Token = "0x4001144")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001AC0")]
		[Address(RVA = "0x1BAD3D0", Offset = "0x1BA93D0", Length = "0x8")]
		get;
		[Token(Token = "0x6001AC1")]
		[Address(RVA = "0x1BAD3D8", Offset = "0x1BA93D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700066B")]
	[field: Token(Token = "0x4001145")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001AC2")]
		[Address(RVA = "0x1BAD3E0", Offset = "0x1BA93E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001AC3")]
		[Address(RVA = "0x1BAD3E8", Offset = "0x1BA93E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700066C")]
	[field: Token(Token = "0x4001146")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AC4")]
		[Address(RVA = "0x1BAD3F0", Offset = "0x1BA93F0", Length = "0x8")]
		get;
		[Token(Token = "0x6001AC5")]
		[Address(RVA = "0x1BAD3F8", Offset = "0x1BA93F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001AC6")]
	[Address(RVA = "0x1BAD400", Offset = "0x1BA9400", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001AC7")]
	[Address(RVA = "0x1BAD408", Offset = "0x1BA9408", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
