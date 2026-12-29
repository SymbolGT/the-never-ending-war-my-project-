using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000418")]
public struct JoinRTCRoomCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700042C")]
	[field: Token(Token = "0x4000BC3")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600123B")]
		[Address(RVA = "0x1B860DC", Offset = "0x1B820DC", Length = "0x8")]
		get;
		[Token(Token = "0x600123C")]
		[Address(RVA = "0x1B860E4", Offset = "0x1B820E4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700042D")]
	[field: Token(Token = "0x4000BC4")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x1B860EC", Offset = "0x1B820EC", Length = "0x8")]
		get;
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x1B860F4", Offset = "0x1B820F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700042E")]
	[field: Token(Token = "0x4000BC5")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600123F")]
		[Address(RVA = "0x1B860FC", Offset = "0x1B820FC", Length = "0x8")]
		get;
		[Token(Token = "0x6001240")]
		[Address(RVA = "0x1B86104", Offset = "0x1B82104", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001241")]
	[Address(RVA = "0x1B8610C", Offset = "0x1B8210C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001242")]
	[Address(RVA = "0x1B86114", Offset = "0x1B82114", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
