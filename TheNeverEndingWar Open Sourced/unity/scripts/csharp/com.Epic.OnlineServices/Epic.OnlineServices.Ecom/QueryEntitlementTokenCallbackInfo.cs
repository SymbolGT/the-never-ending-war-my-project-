using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FC")]
public struct QueryEntitlementTokenCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000609")]
	[field: Token(Token = "0x4001071")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600195E")]
		[Address(RVA = "0x1BA7744", Offset = "0x1BA3744", Length = "0x8")]
		get;
		[Token(Token = "0x600195F")]
		[Address(RVA = "0x1BA774C", Offset = "0x1BA374C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700060A")]
	[field: Token(Token = "0x4001072")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001960")]
		[Address(RVA = "0x1BA7754", Offset = "0x1BA3754", Length = "0x8")]
		get;
		[Token(Token = "0x6001961")]
		[Address(RVA = "0x1BA775C", Offset = "0x1BA375C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700060B")]
	[field: Token(Token = "0x4001073")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001962")]
		[Address(RVA = "0x1BA7764", Offset = "0x1BA3764", Length = "0x8")]
		get;
		[Token(Token = "0x6001963")]
		[Address(RVA = "0x1BA776C", Offset = "0x1BA376C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700060C")]
	[field: Token(Token = "0x4001074")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String EntitlementToken
	{
		[Token(Token = "0x6001964")]
		[Address(RVA = "0x1BA7774", Offset = "0x1BA3774", Length = "0x8")]
		get;
		[Token(Token = "0x6001965")]
		[Address(RVA = "0x1BA777C", Offset = "0x1BA377C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001966")]
	[Address(RVA = "0x1BA7784", Offset = "0x1BA3784", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001967")]
	[Address(RVA = "0x1BA778C", Offset = "0x1BA378C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
