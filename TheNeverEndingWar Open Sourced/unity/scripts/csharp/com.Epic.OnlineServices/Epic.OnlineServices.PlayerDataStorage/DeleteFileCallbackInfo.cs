using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035B")]
public struct DeleteFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000350")]
	[field: Token(Token = "0x40009B3")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000F60")]
		[Address(RVA = "0x1B7AEF0", Offset = "0x1B76EF0", Length = "0x8")]
		get;
		[Token(Token = "0x6000F61")]
		[Address(RVA = "0x1B7AEF8", Offset = "0x1B76EF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000351")]
	[field: Token(Token = "0x40009B4")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000F62")]
		[Address(RVA = "0x1B7AF00", Offset = "0x1B76F00", Length = "0x8")]
		get;
		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x1B7AF08", Offset = "0x1B76F08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000352")]
	[field: Token(Token = "0x40009B5")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x1B7AF10", Offset = "0x1B76F10", Length = "0x8")]
		get;
		[Token(Token = "0x6000F65")]
		[Address(RVA = "0x1B7AF18", Offset = "0x1B76F18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F66")]
	[Address(RVA = "0x1B7AF20", Offset = "0x1B76F20", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000F67")]
	[Address(RVA = "0x1B7AF28", Offset = "0x1B76F28", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
