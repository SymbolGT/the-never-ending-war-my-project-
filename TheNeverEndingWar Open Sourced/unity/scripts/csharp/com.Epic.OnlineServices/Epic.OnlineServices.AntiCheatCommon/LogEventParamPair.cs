using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000725")]
public struct LogEventParamPair
{
	[Token(Token = "0x1700072C")]
	[field: Token(Token = "0x4001366")]
	[field: FieldOffset(Offset = "0x0")]
	public LogEventParamPairParamValue ParamValue
	{
		[Token(Token = "0x6001D9B")]
		[Address(RVA = "0x1BBA11C", Offset = "0x1BB611C", Length = "0x10")]
		get;
		[Token(Token = "0x6001D9C")]
		[Address(RVA = "0x1BBA12C", Offset = "0x1BB612C", Length = "0x20")]
		set;
	}
}
