using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000765")]
public struct GetPersistentSettingOptions
{
	[Token(Token = "0x1700078A")]
	[field: Token(Token = "0x4001467")]
	[field: FieldOffset(Offset = "0x0")]
	public AntiCheatClientPersistentSetting Setting
	{
		[Token(Token = "0x6001EBA")]
		[Address(RVA = "0x1BBD880", Offset = "0x1BB9880", Length = "0x8")]
		get;
		[Token(Token = "0x6001EBB")]
		[Address(RVA = "0x1BBD888", Offset = "0x1BB9888", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700078B")]
	[field: Token(Token = "0x4001468")]
	[field: FieldOffset(Offset = "0x4")]
	public uint OutValueStringBufferLength
	{
		[Token(Token = "0x6001EBC")]
		[Address(RVA = "0x1BBD890", Offset = "0x1BB9890", Length = "0x8")]
		get;
		[Token(Token = "0x6001EBD")]
		[Address(RVA = "0x1BBD898", Offset = "0x1BB9898", Length = "0x8")]
		set;
	}
}
