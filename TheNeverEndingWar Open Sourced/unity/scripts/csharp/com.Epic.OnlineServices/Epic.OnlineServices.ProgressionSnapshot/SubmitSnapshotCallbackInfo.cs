using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030F")]
public struct SubmitSnapshotCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000307")]
	[field: Token(Token = "0x40008F1")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000E58")]
		[Address(RVA = "0x1B76D08", Offset = "0x1B72D08", Length = "0x8")]
		get;
		[Token(Token = "0x6000E59")]
		[Address(RVA = "0x1B76D10", Offset = "0x1B72D10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000308")]
	[field: Token(Token = "0x40008F2")]
	[field: FieldOffset(Offset = "0x4")]
	public uint SnapshotId
	{
		[Token(Token = "0x6000E5A")]
		[Address(RVA = "0x1B76D18", Offset = "0x1B72D18", Length = "0x8")]
		get;
		[Token(Token = "0x6000E5B")]
		[Address(RVA = "0x1B76D20", Offset = "0x1B72D20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000309")]
	[field: Token(Token = "0x40008F3")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000E5C")]
		[Address(RVA = "0x1B76D28", Offset = "0x1B72D28", Length = "0x8")]
		get;
		[Token(Token = "0x6000E5D")]
		[Address(RVA = "0x1B76D30", Offset = "0x1B72D30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0x1B76D38", Offset = "0x1B72D38", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0x1B76D40", Offset = "0x1B72D40", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
