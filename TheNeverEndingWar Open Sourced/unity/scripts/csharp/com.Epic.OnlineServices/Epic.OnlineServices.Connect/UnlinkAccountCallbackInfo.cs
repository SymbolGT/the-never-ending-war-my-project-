using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E6")]
public struct UnlinkAccountCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006F9")]
	[field: Token(Token = "0x400126D")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001CDA")]
		[Address(RVA = "0x1BB68C0", Offset = "0x1BB28C0", Length = "0x8")]
		get;
		[Token(Token = "0x6001CDB")]
		[Address(RVA = "0x1BB68C8", Offset = "0x1BB28C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006FA")]
	[field: Token(Token = "0x400126E")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001CDC")]
		[Address(RVA = "0x1BB68D0", Offset = "0x1BB28D0", Length = "0x8")]
		get;
		[Token(Token = "0x6001CDD")]
		[Address(RVA = "0x1BB68D8", Offset = "0x1BB28D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006FB")]
	[field: Token(Token = "0x400126F")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CDE")]
		[Address(RVA = "0x1BB68E0", Offset = "0x1BB28E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001CDF")]
		[Address(RVA = "0x1BB68E8", Offset = "0x1BB28E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001CE0")]
	[Address(RVA = "0x1BB68F0", Offset = "0x1BB28F0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001CE1")]
	[Address(RVA = "0x1BB68F8", Offset = "0x1BB28F8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
