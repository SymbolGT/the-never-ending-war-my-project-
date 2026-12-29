using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200001A")]
public enum ConfigFieldType
{
	[Token(Token = "0x4000027")]
	Text,
	[Token(Token = "0x4000028")]
	FilePath,
	[Token(Token = "0x4000029")]
	DirectoryPath,
	[Token(Token = "0x400002A")]
	Flag,
	[Token(Token = "0x400002B")]
	Uint,
	[Token(Token = "0x400002C")]
	Ulong,
	[Token(Token = "0x400002D")]
	Float,
	[Token(Token = "0x400002E")]
	Double,
	[Token(Token = "0x400002F")]
	TextList,
	[Token(Token = "0x4000030")]
	Guid,
	[Token(Token = "0x4000031")]
	ProductionEnvironments,
	[Token(Token = "0x4000032")]
	SetOfClientCredentials,
	[Token(Token = "0x4000033")]
	ClientCredentials,
	[Token(Token = "0x4000034")]
	Version,
	[Token(Token = "0x4000035")]
	Deployment,
	[Token(Token = "0x4000036")]
	Enum,
	[Token(Token = "0x4000037")]
	Button,
	[Token(Token = "0x4000038")]
	WrappedInitializeThreadAffinity
}
