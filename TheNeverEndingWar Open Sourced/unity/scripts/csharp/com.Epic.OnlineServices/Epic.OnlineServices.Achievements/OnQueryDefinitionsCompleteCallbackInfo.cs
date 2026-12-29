using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000838")]
public struct OnQueryDefinitionsCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000887")]
	[field: Token(Token = "0x40016EE")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6002233")]
		[Address(RVA = "0x1BCB81C", Offset = "0x1BC781C", Length = "0x8")]
		get;
		[Token(Token = "0x6002234")]
		[Address(RVA = "0x1BCB824", Offset = "0x1BC7824", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000888")]
	[field: Token(Token = "0x40016EF")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002235")]
		[Address(RVA = "0x1BCB82C", Offset = "0x1BC782C", Length = "0x8")]
		get;
		[Token(Token = "0x6002236")]
		[Address(RVA = "0x1BCB834", Offset = "0x1BC7834", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002237")]
	[Address(RVA = "0x1BCB83C", Offset = "0x1BC783C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002238")]
	[Address(RVA = "0x1BCB844", Offset = "0x1BC7844", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
