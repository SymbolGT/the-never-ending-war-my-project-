using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200038B")]
public struct QueryFileListCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000377")]
	[field: Token(Token = "0x4000A0A")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600101F")]
		[Address(RVA = "0x1B7FA8C", Offset = "0x1B7BA8C", Length = "0x8")]
		get;
		[Token(Token = "0x6001020")]
		[Address(RVA = "0x1B7FA94", Offset = "0x1B7BA94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000378")]
	[field: Token(Token = "0x4000A0B")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001021")]
		[Address(RVA = "0x1B7FA9C", Offset = "0x1B7BA9C", Length = "0x8")]
		get;
		[Token(Token = "0x6001022")]
		[Address(RVA = "0x1B7FAA4", Offset = "0x1B7BAA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000379")]
	[field: Token(Token = "0x4000A0C")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001023")]
		[Address(RVA = "0x1B7FAAC", Offset = "0x1B7BAAC", Length = "0x8")]
		get;
		[Token(Token = "0x6001024")]
		[Address(RVA = "0x1B7FAB4", Offset = "0x1B7BAB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700037A")]
	[field: Token(Token = "0x4000A0D")]
	[field: FieldOffset(Offset = "0x18")]
	public uint FileCount
	{
		[Token(Token = "0x6001025")]
		[Address(RVA = "0x1B7FABC", Offset = "0x1B7BABC", Length = "0x8")]
		get;
		[Token(Token = "0x6001026")]
		[Address(RVA = "0x1B7FAC4", Offset = "0x1B7BAC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001027")]
	[Address(RVA = "0x1B7FACC", Offset = "0x1B7BACC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001028")]
	[Address(RVA = "0x1B7FAD4", Offset = "0x1B7BAD4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
