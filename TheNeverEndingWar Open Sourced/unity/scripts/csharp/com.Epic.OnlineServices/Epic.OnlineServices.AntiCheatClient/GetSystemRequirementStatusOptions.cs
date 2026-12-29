using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200076B")]
public struct GetSystemRequirementStatusOptions
{
	[Token(Token = "0x1700078D")]
	[field: Token(Token = "0x4001470")]
	[field: FieldOffset(Offset = "0x0")]
	public AntiCheatCommonClientSystemConfig ClientSystemConfig
	{
		[Token(Token = "0x6001EC6")]
		[Address(RVA = "0x1BBD8BC", Offset = "0x1BB98BC", Length = "0x8")]
		get;
		[Token(Token = "0x6001EC7")]
		[Address(RVA = "0x1BBD8C4", Offset = "0x1BB98C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700078E")]
	[field: Token(Token = "0x4001471")]
	[field: FieldOffset(Offset = "0x4")]
	public uint OutReasonLength
	{
		[Token(Token = "0x6001EC8")]
		[Address(RVA = "0x1BBD8CC", Offset = "0x1BB98CC", Length = "0x8")]
		get;
		[Token(Token = "0x6001EC9")]
		[Address(RVA = "0x1BBD8D4", Offset = "0x1BB98D4", Length = "0x8")]
		set;
	}
}
