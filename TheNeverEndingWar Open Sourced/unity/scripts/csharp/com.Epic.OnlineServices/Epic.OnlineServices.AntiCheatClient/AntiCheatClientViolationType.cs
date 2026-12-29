using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075E")]
public enum AntiCheatClientViolationType
{
	[Token(Token = "0x4001450")]
	Invalid,
	[Token(Token = "0x4001451")]
	IntegrityCatalogNotFound,
	[Token(Token = "0x4001452")]
	IntegrityCatalogError,
	[Token(Token = "0x4001453")]
	IntegrityCatalogCertificateRevoked,
	[Token(Token = "0x4001454")]
	IntegrityCatalogMissingMainExecutable,
	[Token(Token = "0x4001455")]
	GameFileMismatch,
	[Token(Token = "0x4001456")]
	RequiredGameFileNotFound,
	[Token(Token = "0x4001457")]
	UnknownGameFileForbidden,
	[Token(Token = "0x4001458")]
	SystemFileUntrusted,
	[Token(Token = "0x4001459")]
	ForbiddenModuleLoaded,
	[Token(Token = "0x400145A")]
	CorruptedMemory,
	[Token(Token = "0x400145B")]
	ForbiddenToolDetected,
	[Token(Token = "0x400145C")]
	InternalAntiCheatViolation,
	[Token(Token = "0x400145D")]
	CorruptedNetworkMessageFlow,
	[Token(Token = "0x400145E")]
	VirtualMachineNotAllowed,
	[Token(Token = "0x400145F")]
	ForbiddenSystemConfiguration
}
