using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000568")]
public struct AcceptInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000561")]
	[field: Token(Token = "0x4000EBA")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600170F")]
		[Address(RVA = "0x1B9CF10", Offset = "0x1B98F10", Length = "0x8")]
		get;
		[Token(Token = "0x6001710")]
		[Address(RVA = "0x1B9CF18", Offset = "0x1B98F18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000562")]
	[field: Token(Token = "0x4000EBB")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001711")]
		[Address(RVA = "0x1B9CF20", Offset = "0x1B98F20", Length = "0x8")]
		get;
		[Token(Token = "0x6001712")]
		[Address(RVA = "0x1B9CF28", Offset = "0x1B98F28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000563")]
	[field: Token(Token = "0x4000EBC")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001713")]
		[Address(RVA = "0x1B9CF30", Offset = "0x1B98F30", Length = "0x8")]
		get;
		[Token(Token = "0x6001714")]
		[Address(RVA = "0x1B9CF38", Offset = "0x1B98F38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000564")]
	[field: Token(Token = "0x4000EBD")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6001715")]
		[Address(RVA = "0x1B9CF40", Offset = "0x1B98F40", Length = "0x8")]
		get;
		[Token(Token = "0x6001716")]
		[Address(RVA = "0x1B9CF48", Offset = "0x1B98F48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001717")]
	[Address(RVA = "0x1B9CF50", Offset = "0x1B98F50", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001718")]
	[Address(RVA = "0x1B9CF58", Offset = "0x1B98F58", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
